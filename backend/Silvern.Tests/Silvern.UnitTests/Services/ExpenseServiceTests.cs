using NSubstitute;
using Shouldly;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Expenses;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;

namespace Silvern.UnitTests.Services;

public class ExpenseServiceTests
{
    private const int CurrentUserId = 7;
    private const int CategoryId = 3;
    private const int ExpenseId = 11;
    private const string InvalidCategoryMessage = "La categoría no es válida";
    private const string NotFoundMessage = "El gasto no existe";
    private static readonly DateOnly DemoDate = new(2026, 12, 5);

    private readonly IExpenseRepository _expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly ICategoryRepository _categoryRepository = Substitute.For<ICategoryRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly ExpenseService _service;

    public ExpenseServiceTests()
    {
        _currentUserService.UserId.Returns(CurrentUserId);

        _service = new ExpenseService(
            _expenseRepository,
            _categoryRepository,
            _unitOfWork,
            _currentUserService,
            new CreateExpenseRequestValidator(),
            new UpdateExpenseRequestValidator(),
            new ExpenseFilterRequestValidator());
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static CreateExpenseRequest CreateRequest(int? categoryId = CategoryId, decimal? amount = 12.5m)
    {
        return new CreateExpenseRequest(amount, DemoDate, "  Almuerzo ", categoryId, PaymentMethod.Card);
    }

    private static Expense CreateExpense()
    {
        return new Expense(12.5m, DemoDate, "Almuerzo", PaymentMethod.Card, new Category("Comida", CurrentUserId), CurrentUserId);
    }

    [Trait("Case", "CP-GAS-01")]
    [Fact]
    public async Task CreateAsync_ValidRequest_StoresExpenseForCurrentUser()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns(new Category("Comida", CurrentUserId));

        var response = await _service.CreateAsync(CreateRequest(), Token);

        response.Amount.ShouldBe(12.50m);
        response.Description.ShouldBe("Almuerzo");
        response.CategoryName.ShouldBe("Comida");
        response.PaymentMethod.ShouldBe(PaymentMethod.Card);
        await _expenseRepository.Received(1).AddAsync(
            Arg.Is<Expense>(expense => expense.UserId == CurrentUserId),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-01")]
    [Fact]
    public async Task CreateAsync_UnknownOrForeignCategory_ThrowsValidationExceptionOnCategoryId()
    {
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest(), Token));

        exception.Errors[nameof(CreateExpenseRequest.CategoryId)].ShouldBe([InvalidCategoryMessage]);
        await _expenseRepository.DidNotReceive().AddAsync(Arg.Any<Expense>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest(amount: 0), Token));

        exception.Errors.ShouldContainKey(nameof(CreateExpenseRequest.Amount));
        await _categoryRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        await _expenseRepository.DidNotReceive().AddAsync(Arg.Any<Expense>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-03")]
    [Fact]
    public async Task GetByIdAsync_OwnedExpense_ReturnsResponse()
    {
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>())
            .Returns(CreateExpense());

        var response = await _service.GetByIdAsync(ExpenseId, Token);

        response.Amount.ShouldBe(12.50m);
        response.CategoryName.ShouldBe("Comida");
    }

    [Trait("Case", "CP-GAS-03")]
    [Fact]
    public async Task GetByIdAsync_UnknownOrForeignExpense_ThrowsNotFoundException()
    {
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>())
            .Returns((Expense?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(ExpenseId, Token));

        exception.Message.ShouldBe(NotFoundMessage);
    }

    [Fact]
    public async Task GetPagedAsync_ValidFilter_ReturnsPagedResponseForCurrentUser()
    {
        var filter = new ExpenseFilterRequest { Page = 2, PageSize = 1, CategoryId = CategoryId };
        _expenseRepository.GetPagedAsync(CurrentUserId, filter, Arg.Any<CancellationToken>())
            .Returns((new List<Expense> { CreateExpense() }, 3));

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
        var filter = new ExpenseFilterRequest { From = new DateOnly(2026, 12, 6), To = DemoDate };

        await Should.ThrowAsync<ValidationException>(() => _service.GetPagedAsync(filter, Token));

        await _expenseRepository.DidNotReceive().GetPagedAsync(
            Arg.Any<int>(), Arg.Any<ExpenseFilterRequest>(), Arg.Any<CancellationToken>());
    }

    private static UpdateExpenseRequest UpdateRequest(int? categoryId = CategoryId, decimal? amount = 20m)
    {
        return new UpdateExpenseRequest(amount, DemoDate, " Cena ", categoryId, PaymentMethod.Cash);
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesExpenseWithValidatedCategory()
    {
        var expense = CreateExpense();
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>()).Returns(expense);
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns(new Category("Ocio", CurrentUserId));

        var response = await _service.UpdateAsync(ExpenseId, UpdateRequest(), Token);

        response.Amount.ShouldBe(20.00m);
        response.Description.ShouldBe("Cena");
        response.CategoryName.ShouldBe("Ocio");
        response.PaymentMethod.ShouldBe(PaymentMethod.Cash);
        await _categoryRepository.Received(1).GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task UpdateAsync_UnknownOrForeignCategory_ThrowsValidationExceptionOnCategoryId()
    {
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>()).Returns(CreateExpense());
        _categoryRepository.GetByIdAsync(CurrentUserId, CategoryId, Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(ExpenseId, UpdateRequest(), Token));

        exception.Errors[nameof(UpdateExpenseRequest.CategoryId)].ShouldBe([InvalidCategoryMessage]);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task UpdateAsync_UnknownOrForeignExpense_ThrowsNotFoundException()
    {
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>())
            .Returns((Expense?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.UpdateAsync(ExpenseId, UpdateRequest(), Token));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_InvalidRequest_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(ExpenseId, UpdateRequest(amount: -1), Token));

        exception.Errors.ShouldContainKey(nameof(UpdateExpenseRequest.Amount));
        await _expenseRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task DeleteAsync_OwnedExpense_RemovesAndSaves()
    {
        var expense = CreateExpense();
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>()).Returns(expense);

        await _service.DeleteAsync(ExpenseId, Token);

        _expenseRepository.Received(1).Remove(expense);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-GAS-05")]
    [Fact]
    public async Task DeleteAsync_UnknownOrForeignExpense_ThrowsNotFoundException()
    {
        _expenseRepository.GetByIdAsync(CurrentUserId, ExpenseId, Arg.Any<CancellationToken>())
            .Returns((Expense?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(ExpenseId, Token));

        _expenseRepository.DidNotReceive().Remove(Arg.Any<Expense>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
