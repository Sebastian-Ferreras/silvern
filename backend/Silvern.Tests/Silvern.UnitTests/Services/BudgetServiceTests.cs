using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Budgets;
using Silvern.Domain.Entities;

namespace Silvern.UnitTests.Services;

public class BudgetServiceTests
{
    private const int CurrentUserId = 7;
    private const int CategoryId = 3;
    private const int BudgetId = 11;
    private const int DemoYear = 2026;
    private const int DemoMonth = 12;
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const string NotFoundMessage = "El presupuesto no existe";
    private const string AlreadyExistsMessage = "Ya existe un presupuesto para esa categoría en ese mes";

    private readonly IBudgetRepository _budgetRepository = Substitute.For<IBudgetRepository>();
    private readonly ICategoryRepository _categoryRepository = Substitute.For<ICategoryRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly BudgetService _service;

    public BudgetServiceTests()
    {
        _currentUserService.UserId.Returns(CurrentUserId);

        _service = new BudgetService(
            _budgetRepository,
            _categoryRepository,
            _unitOfWork,
            _currentUserService,
            new CreateBudgetRequestValidator(),
            new UpdateBudgetRequestValidator(),
            new BudgetFilterRequestValidator());
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static CreateBudgetRequest CreateRequest(int? categoryId = CategoryId, decimal? limitAmount = 300.5m)
    {
        return new CreateBudgetRequest(categoryId, DemoYear, DemoMonth, limitAmount);
    }

    private static UpdateBudgetRequest UpdateRequest(int? categoryId = CategoryId, decimal? limitAmount = 200m)
    {
        return new UpdateBudgetRequest(categoryId, DemoYear, DemoMonth, limitAmount);
    }

    private static Budget CreateBudget(Category? category = null)
    {
        return new Budget(DemoYear, DemoMonth, 300.5m, category ?? new Category("Comida", CurrentUserId), CurrentUserId);
    }

    private Category GivenOwnedCategory(string name = "Comida")
    {
        var category = new Category(name, CurrentUserId);
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>()).Returns(category);

        return category;
    }

    [Trait("Case", "CP-PRE-01")]
    [Fact]
    public async Task CreateAsync_ValidRequest_StoresBudgetForCurrentUser()
    {
        GivenOwnedCategory();

        var response = await _service.CreateAsync(CreateRequest(), Token);

        response.Year.ShouldBe(DemoYear);
        response.Month.ShouldBe(DemoMonth);
        response.LimitAmount.ShouldBe(300.50m);
        response.CategoryName.ShouldBe("Comida");
        await _budgetRepository.Received(1).AddAsync(
            Arg.Is<Budget>(budget => budget.UserId == CurrentUserId),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest(limitAmount: 0), Token));

        exception.Errors.ShouldContainKey(nameof(CreateBudgetRequest.LimitAmount));
        await _categoryRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _budgetRepository.DidNotReceive().AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task CreateAsync_UnknownOrForeignCategory_ThrowsValidationExceptionOnCategoryId()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest(), Token));

        exception.Errors[nameof(CreateBudgetRequest.CategoryId)].ShouldBe([InvalidCategoryMessage]);
        await _budgetRepository.DidNotReceive().AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task CreateAsync_ExistingCombination_ThrowsConflictException()
    {
        var category = GivenOwnedCategory();
        _budgetRepository.ExistsAsync(
            CurrentUserId, category.Id, DemoYear, DemoMonth, null, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(), Token));

        exception.Message.ShouldBe(AlreadyExistsMessage);
        await _budgetRepository.DidNotReceive().AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task CreateAsync_ConcurrentDuplicateOnSave_ThrowsAlreadyExistsMessage()
    {
        GivenOwnedCategory();
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("mensaje interno del proveedor"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest(), Token));

        exception.Message.ShouldBe(AlreadyExistsMessage);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetByIdAsync_OwnedBudget_ReturnsResponse()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>())
            .Returns(CreateBudget());

        var response = await _service.GetByIdAsync(BudgetId, Token);

        response.LimitAmount.ShouldBe(300.50m);
        response.CategoryName.ShouldBe("Comida");
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetByIdAsync_UnknownOrForeignBudget_ThrowsNotFoundException()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(BudgetId, Token));

        exception.Message.ShouldBe(NotFoundMessage);
    }

    [Fact]
    public async Task GetPagedAsync_ValidFilter_ReturnsPagedResponseForCurrentUser()
    {
        var filter = new BudgetFilterRequest { Page = 2, PageSize = 1, Year = DemoYear, Month = DemoMonth };
        _budgetRepository.GetPagedAsync(CurrentUserId, filter, Arg.Any<CancellationToken>())
            .Returns((new List<Budget> { CreateBudget() }, 3));

        var response = await _service.GetPagedAsync(filter, Token);

        response.Items.Count.ShouldBe(1);
        response.Page.ShouldBe(2);
        response.PageSize.ShouldBe(1);
        response.TotalCount.ShouldBe(3);
        response.TotalPages.ShouldBe(3);
    }

    [Fact]
    public async Task GetPagedAsync_InvalidFilter_ThrowsValidationExceptionWithoutQuerying()
    {
        var filter = new BudgetFilterRequest { Month = 13 };

        await Should.ThrowAsync<ValidationException>(() => _service.GetPagedAsync(filter, Token));

        await _budgetRepository.DidNotReceive().GetPagedAsync(
            Arg.Any<int>(), Arg.Any<BudgetFilterRequest>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesBudgetWithValidatedCategory()
    {
        var budget = CreateBudget();
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(budget);
        GivenOwnedCategory("Ocio");

        var response = await _service.UpdateAsync(BudgetId, UpdateRequest(), Token);

        response.LimitAmount.ShouldBe(200.00m);
        response.CategoryName.ShouldBe("Ocio");
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task UpdateAsync_KeepingOwnCombination_ExcludesItselfFromDuplicateCheck()
    {
        var budget = CreateBudget();
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(budget);
        var category = GivenOwnedCategory();

        var response = await _service.UpdateAsync(BudgetId, UpdateRequest(), Token);

        response.LimitAmount.ShouldBe(200.00m);
        await _budgetRepository.Received(1).ExistsAsync(
            CurrentUserId, category.Id, DemoYear, DemoMonth, budget.Id, Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task UpdateAsync_CombinationUsedByAnotherBudget_ThrowsConflictExceptionAndKeepsLimit()
    {
        var budget = CreateBudget();
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(budget);
        var category = GivenOwnedCategory();
        _budgetRepository.ExistsAsync(
            CurrentUserId, category.Id, DemoYear, DemoMonth, budget.Id, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.UpdateAsync(BudgetId, UpdateRequest(), Token));

        exception.Message.ShouldBe(AlreadyExistsMessage);
        budget.LimitAmount.ShouldBe(300.5m);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task UpdateAsync_ConcurrentDuplicateOnSave_ThrowsAlreadyExistsMessage()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(CreateBudget());
        GivenOwnedCategory();
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("mensaje interno del proveedor"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => _service.UpdateAsync(BudgetId, UpdateRequest(), Token));

        exception.Message.ShouldBe(AlreadyExistsMessage);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task UpdateAsync_UnknownOrForeignCategory_ThrowsValidationExceptionOnCategoryId()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(CreateBudget());
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(BudgetId, UpdateRequest(), Token));

        exception.Errors[nameof(UpdateBudgetRequest.CategoryId)].ShouldBe([InvalidCategoryMessage]);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task UpdateAsync_UnknownOrForeignBudget_ThrowsNotFoundException()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.UpdateAsync(BudgetId, UpdateRequest(), Token));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(BudgetId, UpdateRequest(limitAmount: -1), Token));

        exception.Errors.ShouldContainKey(nameof(UpdateBudgetRequest.LimitAmount));
        await _budgetRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-05")]
    [Fact]
    public async Task DeleteAsync_OwnedBudget_RemovesAndSaves()
    {
        var budget = CreateBudget();
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>()).Returns(budget);

        await _service.DeleteAsync(BudgetId, Token);

        _budgetRepository.Received(1).Remove(budget);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task DeleteAsync_UnknownOrForeignBudget_ThrowsNotFoundException()
    {
        _budgetRepository.GetByIdAsync(CurrentUserId, BudgetId, Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(BudgetId, Token));

        _budgetRepository.DidNotReceive().Remove(Arg.Any<Budget>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
