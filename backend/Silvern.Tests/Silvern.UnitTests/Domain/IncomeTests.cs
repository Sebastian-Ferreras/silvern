using Shouldly;
using Silvern.Domain.Entities;
using Silvern.Domain.Exceptions;

namespace Silvern.UnitTests.Domain;

public class IncomeTests
{
    private const int ValidUserId = 1;
    private const decimal ValidAmount = 12.5m;
    private const string ValidSource = "Salario";
    private static readonly DateOnly ValidDate = new(2026, 12, 5);

    private static Income CreateIncome()
    {
        return new Income(ValidAmount, ValidDate, ValidSource, "Pago mensual", ValidUserId);
    }

    [Fact]
    public void Constructor_ValidData_CreatesIncome()
    {
        var income = new Income(ValidAmount, ValidDate, ValidSource, "Pago mensual", ValidUserId);

        income.Amount.ShouldBe(ValidAmount);
        income.Date.ShouldBe(ValidDate);
        income.Source.ShouldBe(ValidSource);
        income.Description.ShouldBe("Pago mensual");
        income.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void Constructor_NonPositiveAmount_ThrowsBusinessRuleException(double amount)
    {
        Should.Throw<BusinessRuleException>(() =>
            new Income((decimal)amount, ValidDate, ValidSource, null, ValidUserId));
    }

    [Fact]
    public void Constructor_MinimumAmount_CreatesIncome()
    {
        var income = new Income(0.01m, ValidDate, ValidSource, null, ValidUserId);

        income.Amount.ShouldBe(0.01m);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespaceSource_ThrowsBusinessRuleException(string source)
    {
        Should.Throw<BusinessRuleException>(() =>
            new Income(ValidAmount, ValidDate, source, null, ValidUserId));
    }

    [Fact]
    public void Constructor_SourceAndDescriptionWithSpaces_TrimsBoth()
    {
        var income = new Income(ValidAmount, ValidDate, "  Salario  ", "  Pago mensual  ", ValidUserId);

        income.Source.ShouldBe("Salario");
        income.Description.ShouldBe("Pago mensual");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyDescription_StoresNull(string? description)
    {
        var income = new Income(ValidAmount, ValidDate, ValidSource, description, ValidUserId);

        income.Description.ShouldBeNull();
    }

    [Fact]
    public void Update_ValidData_ChangesFieldsAndKeepsUser()
    {
        var income = CreateIncome();
        var newDate = new DateOnly(2026, 12, 6);

        income.Update(40m, newDate, "  Freelance  ", "  Proyecto  ");

        income.Amount.ShouldBe(40m);
        income.Date.ShouldBe(newDate);
        income.Source.ShouldBe("Freelance");
        income.Description.ShouldBe("Proyecto");
        income.UserId.ShouldBe(ValidUserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Update_NonPositiveAmount_ThrowsAndKeepsValues(double amount)
    {
        var income = CreateIncome();

        Should.Throw<BusinessRuleException>(() =>
            income.Update((decimal)amount, ValidDate, ValidSource, null));

        income.Amount.ShouldBe(ValidAmount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_EmptyOrWhitespaceSource_ThrowsAndKeepsValues(string source)
    {
        var income = CreateIncome();

        Should.Throw<BusinessRuleException>(() =>
            income.Update(ValidAmount, ValidDate, source, null));

        income.Source.ShouldBe(ValidSource);
    }

    [Fact]
    public void Update_EmptyDescription_StoresNull()
    {
        var income = CreateIncome();

        income.Update(ValidAmount, ValidDate, ValidSource, "  ");

        income.Description.ShouldBeNull();
    }
}
