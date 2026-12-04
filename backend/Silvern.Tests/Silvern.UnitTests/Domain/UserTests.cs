using Shouldly;
using Silvern.Domain.Entities;
using Silvern.Domain.Exceptions;

namespace Silvern.UnitTests.Domain;

public class UserTests
{
    private const string ValidName = "Usuario Demo";
    private const string ValidEmail = "demo@silvern.test";
    private const string ValidHash = "$2a$11$hash";

    [Fact]
    public void Constructor_ValidData_CreatesUser()
    {
        var user = new User(ValidName, ValidEmail, ValidHash);

        user.Name.ShouldBe(ValidName);
        user.Email.ShouldBe(ValidEmail);
        user.PasswordHash.ShouldBe(ValidHash);
    }

    [Fact]
    public void Constructor_EmailWithUppercaseAndSpaces_NormalizesEmail()
    {
        var user = new User(ValidName, "  Demo@Silvern.TEST  ", ValidHash);

        user.Email.ShouldBe(ValidEmail);
    }

    [Fact]
    public void Constructor_NameWithSpaces_TrimsName()
    {
        var user = new User("  Usuario Demo  ", ValidEmail, ValidHash);

        user.Name.ShouldBe(ValidName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_EmptyName_ThrowsBusinessRuleException(string? name)
    {
        Should.Throw<BusinessRuleException>(() => new User(name!, ValidEmail, ValidHash));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_EmptyEmail_ThrowsBusinessRuleException(string? email)
    {
        Should.Throw<BusinessRuleException>(() => new User(ValidName, email!, ValidHash));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_EmptyPasswordHash_ThrowsBusinessRuleException(string? passwordHash)
    {
        Should.Throw<BusinessRuleException>(() => new User(ValidName, ValidEmail, passwordHash!));
    }
}
