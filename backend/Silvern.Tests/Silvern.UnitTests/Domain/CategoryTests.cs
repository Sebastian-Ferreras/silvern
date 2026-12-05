using Shouldly;
using Silvern.Domain.Entities;
using Silvern.Domain.Exceptions;

namespace Silvern.UnitTests.Domain;

public class CategoryTests
{
    private const string ValidName = "Comida";
    private const int ValidUserId = 1;

    [Fact]
    public void Constructor_ValidData_CreatesCategory()
    {
        var category = new Category(ValidName, ValidUserId);

        category.Name.ShouldBe(ValidName);
        category.NormalizedName.ShouldBe("COMIDA");
        category.UserId.ShouldBe(ValidUserId);
    }

    [Fact]
    public void Constructor_NameWithExtraSpaces_TrimsAndCollapsesSpaces()
    {
        var category = new Category("  Comida   fuera \t de  casa  ", ValidUserId);

        category.Name.ShouldBe("Comida fuera de casa");
        category.NormalizedName.ShouldBe("COMIDA FUERA DE CASA");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_EmptyName_ThrowsBusinessRuleException(string? name)
    {
        Should.Throw<BusinessRuleException>(() => new Category(name!, ValidUserId));
    }

    [Fact]
    public void Rename_ValidName_UpdatesNameAndNormalizedName()
    {
        var category = new Category(ValidName, ValidUserId);

        category.Rename("  Transporte   publico ");

        category.Name.ShouldBe("Transporte publico");
        category.NormalizedName.ShouldBe("TRANSPORTE PUBLICO");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Rename_EmptyName_ThrowsBusinessRuleException(string? name)
    {
        var category = new Category(ValidName, ValidUserId);

        Should.Throw<BusinessRuleException>(() => category.Rename(name!));
        category.Name.ShouldBe(ValidName);
    }

    [Theory]
    [InlineData("comida", "COMIDA")]
    [InlineData("  Comida   Rapida ", "COMIDA RAPIDA")]
    public void NormalizeName_VariousInputs_ReturnsTrimmedCollapsedUppercase(string input, string expected)
    {
        Category.NormalizeName(input).ShouldBe(expected);
    }
}
