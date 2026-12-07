using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using Silvern.Application.DTOs.Common;
using Silvern.Application.DTOs.Request.Categories;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Categories;
using Silvern.Application.Validators.Common;
using Silvern.Domain.Entities;

namespace Silvern.UnitTests.Services;

public class CategoryServiceTests
{
    private const int CurrentUserId = 7;
    private const string DemoName = "Comida";
    private const string DemoNormalizedName = "COMIDA";
    private const string NameAlreadyExistsMessage = "Ya existe una categoría con ese nombre";
    private const string NotFoundMessage = "La categoría no existe";
    private const string HasRelatedRecordsMessage = "La categoría tiene gastos o presupuestos asociados";

    private readonly ICategoryRepository _categoryRepository = Substitute.For<ICategoryRepository>();
    private readonly IExpenseRepository _expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly IBudgetRepository _budgetRepository = Substitute.For<IBudgetRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _currentUserService.UserId.Returns(CurrentUserId);

        _service = new CategoryService(
            _categoryRepository,
            _expenseRepository,
            _budgetRepository,
            _unitOfWork,
            _currentUserService,
            new CreateCategoryRequestValidator(),
            new UpdateCategoryRequestValidator(),
            new PaginationParamsValidator());
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Trait("Case", "CP-CAT-01")]
    [Fact]
    public async Task CreateAsync_ValidRequest_StoresNormalizedCategoryForCurrentUser()
    {
        var response = await _service.CreateAsync(new CreateCategoryRequest("  Comida   fuera "), Token);

        response.Name.ShouldBe("Comida fuera");
        await _categoryRepository.Received(1).ExistsByNormalizedNameAsync(
            CurrentUserId, "COMIDA FUERA", null, Arg.Any<CancellationToken>());
        await _categoryRepository.Received(1).AddAsync(
            Arg.Is<Category>(category => category.UserId == CurrentUserId && category.NormalizedName == "COMIDA FUERA"),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task CreateAsync_EmptyName_ThrowsValidationExceptionWithoutQuerying(string? name)
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(new CreateCategoryRequest(name), Token));

        exception.Errors.ShouldContainKey(nameof(CreateCategoryRequest.Name));
        await _categoryRepository.DidNotReceive().ExistsByNormalizedNameAsync(
            Arg.Any<int>(), Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>());
        await _categoryRepository.DidNotReceive().AddAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_NameTooLong_ThrowsValidationException()
    {
        var request = new CreateCategoryRequest(new string('a', CategoryValidationRules.NameMaxLength + 1));

        await Should.ThrowAsync<ValidationException>(() => _service.CreateAsync(request, Token));
    }

    [Trait("Case", "CP-CAT-02")]
    [Fact]
    public async Task CreateAsync_ExistingName_ThrowsConflictException()
    {
        _categoryRepository.ExistsByNormalizedNameAsync(
            CurrentUserId, DemoNormalizedName, null, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.CreateAsync(new CreateCategoryRequest(" comida "), Token));

        exception.Message.ShouldBe(NameAlreadyExistsMessage);
        await _categoryRepository.DidNotReceive().AddAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-02")]
    [Fact]
    public async Task CreateAsync_ConcurrentDuplicateOnSave_ThrowsNameAlreadyExistsMessage()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("mensaje interno del proveedor"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.CreateAsync(new CreateCategoryRequest(DemoName), Token));

        exception.Message.ShouldBe(NameAlreadyExistsMessage);
    }

    [Fact]
    public async Task GetByIdAsync_OwnCategory_ReturnsResponse()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>())
            .Returns(new Category(DemoName, CurrentUserId));

        var response = await _service.GetByIdAsync(3, Token);

        response.Name.ShouldBe(DemoName);
    }

    [Fact]
    public async Task GetByIdAsync_MissingOrForeignCategory_ThrowsNotFoundException()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(3, Token));

        exception.Message.ShouldBe(NotFoundMessage);
    }

    [Fact]
    public async Task GetPagedAsync_ValidPagination_ReturnsPagedResponseForCurrentUser()
    {
        IReadOnlyList<Category> items = [new Category("Casa", CurrentUserId), new Category("Comida", CurrentUserId)];
        _categoryRepository.GetPagedAsync(CurrentUserId, 2, 2, Arg.Any<CancellationToken>()).Returns((items, 5));

        var response = await _service.GetPagedAsync(new PaginationParams { Page = 2, PageSize = 2 }, Token);

        response.Items.Select(item => item.Name).ShouldBe(["Casa", "Comida"]);
        response.Page.ShouldBe(2);
        response.PageSize.ShouldBe(2);
        response.TotalCount.ShouldBe(5);
        response.TotalPages.ShouldBe(3);
    }

    [Fact]
    public async Task GetPagedAsync_InvalidPagination_ThrowsValidationExceptionWithoutQuerying()
    {
        await Should.ThrowAsync<ValidationException>(
            () => _service.GetPagedAsync(new PaginationParams { PageSize = 101 }, Token));

        await _categoryRepository.DidNotReceive().GetPagedAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task UpdateAsync_ValidName_RenamesCategory()
    {
        var category = new Category(DemoName, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);

        var response = await _service.UpdateAsync(3, new UpdateCategoryRequest("  Transporte  "), Token);

        response.Name.ShouldBe("Transporte");
        category.NormalizedName.ShouldBe("TRANSPORTE");
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task UpdateAsync_SameCategoryChangingOnlyCase_ExcludesItselfFromDuplicateCheck()
    {
        var category = new Category(DemoName, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);

        var response = await _service.UpdateAsync(3, new UpdateCategoryRequest("COMIDA"), Token);

        response.Name.ShouldBe("COMIDA");
        await _categoryRepository.Received(1).ExistsByNormalizedNameAsync(
            CurrentUserId, DemoNormalizedName, category.Id, Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task UpdateAsync_ExistingName_ThrowsConflictExceptionAndKeepsName()
    {
        var category = new Category("Casa", CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);
        _categoryRepository.ExistsByNormalizedNameAsync(
            CurrentUserId, DemoNormalizedName, category.Id, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.UpdateAsync(3, new UpdateCategoryRequest(DemoName), Token));

        exception.Message.ShouldBe(NameAlreadyExistsMessage);
        category.Name.ShouldBe("Casa");
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_ConcurrentDuplicateOnSave_ThrowsNameAlreadyExistsMessage()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>())
            .Returns(new Category("Casa", CurrentUserId));
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("mensaje interno del proveedor"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.UpdateAsync(3, new UpdateCategoryRequest(DemoName), Token));

        exception.Message.ShouldBe(NameAlreadyExistsMessage);
    }

    [Fact]
    public async Task UpdateAsync_EmptyName_ThrowsValidationExceptionWithoutQuerying()
    {
        await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(3, new UpdateCategoryRequest("  "), Token));

        await _categoryRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-05")]
    [Fact]
    public async Task UpdateAsync_MissingOrForeignCategory_ThrowsNotFoundException()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(
            () => _service.UpdateAsync(3, new UpdateCategoryRequest(DemoName), Token));

        exception.Message.ShouldBe(NotFoundMessage);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-06")]
    [Fact]
    public async Task DeleteAsync_OwnCategory_RemovesAndSaves()
    {
        var category = new Category(DemoName, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);

        await _service.DeleteAsync(3, Token);

        _categoryRepository.Received(1).Remove(category);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-06")]
    [Fact]
    public async Task DeleteAsync_MissingOrForeignCategory_ThrowsNotFoundException()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(3, Token));

        exception.Message.ShouldBe(NotFoundMessage);
        _categoryRepository.DidNotReceive().Remove(Arg.Any<Category>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-07")]
    [Fact]
    public async Task DeleteAsync_CategoryWithExpenses_ThrowsConflictException()
    {
        var category = new Category(DemoName, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);
        _expenseRepository.ExistsByCategoryAsync(CurrentUserId, category.Id, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(() => _service.DeleteAsync(3, Token));

        exception.Message.ShouldBe(HasRelatedRecordsMessage);
        _categoryRepository.DidNotReceive().Remove(Arg.Any<Category>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-CAT-08")]
    [Fact]
    public async Task DeleteAsync_CategoryWithBudgets_ThrowsConflictException()
    {
        var category = new Category(DemoName, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, 3, Arg.Any<CancellationToken>()).Returns(category);
        _budgetRepository.ExistsByCategoryAsync(CurrentUserId, category.Id, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(() => _service.DeleteAsync(3, Token));

        exception.Message.ShouldBe(HasRelatedRecordsMessage);
        _categoryRepository.DidNotReceive().Remove(Arg.Any<Category>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
