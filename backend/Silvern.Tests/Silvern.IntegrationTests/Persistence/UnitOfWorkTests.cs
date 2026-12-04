using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class UnitOfWorkTests
{
    [Trait("Case", "CP-AUT-02")]
    [Fact]
    public async Task SaveChangesAsync_UsersWithSameEmail_ThrowsConflictException()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        context.Users.Add(new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a"));
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Users.Add(new User(AuthTestHelper.OtherDemoName, AuthTestHelper.DemoEmail, "hash-b"));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken));

        exception.Message.ShouldBe("Ya existe un registro con esos datos");
    }
}
