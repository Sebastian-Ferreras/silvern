using NSubstitute;
using Shouldly;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Application.Interfaces.Security;
using Silvern.Application.Services;
using Silvern.Application.Validators.Incomes;
using Silvern.Domain.Entities;

namespace Silvern.UnitTests.Services;

public class IncomeServiceTests
{
    private const int CurrentUserId = 7;
    private const int IncomeId = 11;
    private const string NotFoundMessage = "El ingreso no existe";
    private static readonly DateOnly DemoDate = new(2026, 12, 5);

    private readonly IIncomeRepository _incomeRepository = Substitute.For<IIncomeRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();
    private readonly IncomeService _service;

    public IncomeServiceTests()
    {
        _currentUserService.UserId.Returns(CurrentUserId);

        _service = new IncomeService(
            _incomeRepository,
            _unitOfWork,
            _currentUserService,
            new CreateIncomeRequestValidator(),
            new UpdateIncomeRequestValidator(),
            new IncomeFilterRequestValidator());
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private static CreateIncomeRequest CreateRequest(decimal? amount = 12.5m)
    {
        return new CreateIncomeRequest(amount, DemoDate, "  Salario ", "  Pago mensual ");
    }

    private static UpdateIncomeRequest UpdateRequest(decimal? amount = 20m)
    {
        return new UpdateIncomeRequest(amount, DemoDate, " Freelance ", " Proyecto ");
    }

    private static Income CreateIncome()
    {
        return new Income(12.5m, DemoDate, "Salario", "Pago mensual", CurrentUserId);
    }

    [Trait("Case", "CP-ING-02")]
    [Fact]
    public async Task CreateAsync_ValidRequest_StoresIncomeForCurrentUser()
    {
        var response = await _service.CreateAsync(CreateRequest(), Token);

        response.Amount.ShouldBe(12.50m);
        response.Source.ShouldBe("Salario");
        response.Description.ShouldBe("Pago mensual");
        await _incomeRepository.Received(1).AddAsync(
            Arg.Is<Income>(income => income.UserId == CurrentUserId),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-02")]
    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationExceptionWithoutSaving()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest(amount: 0), Token));

        exception.Errors.ShouldContainKey(nameof(CreateIncomeRequest.Amount));
        await _incomeRepository.DidNotReceive().AddAsync(Arg.Any<Income>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetByIdAsync_OwnedIncome_ReturnsResponse()
    {
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>())
            .Returns(CreateIncome());

        var response = await _service.GetByIdAsync(IncomeId, Token);

        response.Amount.ShouldBe(12.50m);
        response.Source.ShouldBe("Salario");
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetByIdAsync_UnknownOrForeignIncome_ThrowsNotFoundException()
    {
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>())
            .Returns((Income?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() => _service.GetByIdAsync(IncomeId, Token));

        exception.Message.ShouldBe(NotFoundMessage);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetPagedAsync_ValidFilter_ReturnsPagedResponseForCurrentUser()
    {
        var filter = new IncomeFilterRequest { Page = 2, PageSize = 1 };
        _incomeRepository.GetPagedAsync(CurrentUserId, filter, Arg.Any<CancellationToken>())
            .Returns((new List<Income> { CreateIncome() }, 3));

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
        var filter = new IncomeFilterRequest { From = new DateOnly(2026, 12, 6), To = DemoDate };

        await Should.ThrowAsync<ValidationException>(() => _service.GetPagedAsync(filter, Token));

        await _incomeRepository.DidNotReceive().GetPagedAsync(
            Arg.Any<int>(), Arg.Any<IncomeFilterRequest>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesIncomeAndSaves()
    {
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>())
            .Returns(CreateIncome());

        var response = await _service.UpdateAsync(IncomeId, UpdateRequest(), Token);

        response.Amount.ShouldBe(20.00m);
        response.Source.ShouldBe("Freelance");
        response.Description.ShouldBe("Proyecto");
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task UpdateAsync_UnknownOrForeignIncome_ThrowsNotFoundException()
    {
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>())
            .Returns((Income?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.UpdateAsync(IncomeId, UpdateRequest(), Token));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-02")]
    [Fact]
    public async Task UpdateAsync_InvalidRequest_ThrowsValidationExceptionWithoutQuerying()
    {
        var exception = await Should.ThrowAsync<ValidationException>(
            () => _service.UpdateAsync(IncomeId, UpdateRequest(amount: -1), Token));

        exception.Errors.ShouldContainKey(nameof(UpdateIncomeRequest.Amount));
        await _incomeRepository.DidNotReceive().GetByIdAsync(
            Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task DeleteAsync_OwnedIncome_RemovesAndSaves()
    {
        var income = CreateIncome();
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>()).Returns(income);

        await _service.DeleteAsync(IncomeId, Token);

        _incomeRepository.Received(1).Remove(income);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task DeleteAsync_UnknownOrForeignIncome_ThrowsNotFoundException()
    {
        _incomeRepository.GetByIdAsync(CurrentUserId, IncomeId, Arg.Any<CancellationToken>())
            .Returns((Income?)null);

        await Should.ThrowAsync<NotFoundException>(() => _service.DeleteAsync(IncomeId, Token));

        _incomeRepository.DidNotReceive().Remove(Arg.Any<Income>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
