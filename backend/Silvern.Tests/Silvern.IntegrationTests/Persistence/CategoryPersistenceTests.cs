using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class CategoryPersistenceTests
{
    private const string FoodName = "Comida";
    private const string FoodNameOtherCase = " comida ";

    [Trait("Case", "CP-CAT-02")]
    [Fact]
    public async Task SaveChangesAsync_CategoriesWithSameNormalizedNameAndUser_ThrowsConflictException()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var user = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
        context.Users.Add(user);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categories.Add(new Category(FoodName, user.Id));
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categories.Add(new Category(FoodNameOtherCase, user.Id));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken));

        exception.Message.ShouldBe("Ya existe un registro con esos datos");
    }

    [Trait("Case", "CP-CAT-03")]
    [Fact]
    public async Task SaveChangesAsync_CategoriesWithSameNameAndDifferentUsers_SavesBoth()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var firstUser = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
        var secondUser = new User(AuthTestHelper.OtherDemoName, AuthTestHelper.OtherDemoEmail, "hash-b");
        context.Users.AddRange(firstUser, secondUser);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Categories.AddRange(new Category(FoodName, firstUser.Id), new Category(FoodName, secondUser.Id));

        var saved = await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);

        saved.ShouldBe(2);
    }
}
