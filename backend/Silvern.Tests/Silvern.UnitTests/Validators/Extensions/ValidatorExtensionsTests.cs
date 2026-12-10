using FluentValidation;
using Shouldly;
using Silvern.Application.Validators.Extensions;
using ValidationException = Silvern.Application.Exceptions.ValidationException;

namespace Silvern.UnitTests.Validators.Extensions;

public class ValidatorExtensionsTests
{
    private const string RequiredMessage = "El nombre es obligatorio";
    private const string LengthMessage = "El nombre es demasiado corto";
    private const string EmailMessage = "El correo es obligatorio";

    private readonly SampleValidator _validator = new();

    [Fact]
    public async Task ValidateOrThrowAsync_ValidRequest_DoesNotThrow()
    {
        var request = new SampleRequest("Usuario Demo", "demo@silvern.test");

        await _validator.ValidateOrThrowAsync(request, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task ValidateOrThrowAsync_InvalidRequest_ThrowsValidationException()
    {
        var request = new SampleRequest("", "demo@silvern.test");

        await Should.ThrowAsync<ValidationException>(
            () => _validator.ValidateOrThrowAsync(request, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ValidateOrThrowAsync_InvalidRequest_GroupsErrorsByProperty()
    {
        var request = new SampleRequest("", "");

        var exception = await Should.ThrowAsync<ValidationException>(
            () => _validator.ValidateOrThrowAsync(request, TestContext.Current.CancellationToken));

        exception.Errors.Keys.ShouldBe([nameof(SampleRequest.Name), nameof(SampleRequest.Email)], ignoreOrder: true);
        exception.Errors[nameof(SampleRequest.Name)].ShouldBe([RequiredMessage, LengthMessage], ignoreOrder: true);
        exception.Errors[nameof(SampleRequest.Email)].ShouldBe([EmailMessage]);
    }

    private record SampleRequest(string Name, string Email);

    private class SampleValidator : AbstractValidator<SampleRequest>
    {
        public SampleValidator()
        {
            RuleFor(request => request.Name)
                .NotEmpty().WithMessage(RequiredMessage)
                .MinimumLength(2).WithMessage(LengthMessage);

            RuleFor(request => request.Email)
                .NotEmpty().WithMessage(EmailMessage);
        }
    }
}
