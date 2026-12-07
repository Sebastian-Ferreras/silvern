using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class BudgetPersistenceTests
{
    private const string FoodName = "Comida";
    private const string TransportName = "Transporte";
    private const int SavedYear = 2026;
    private const int SavedMonth = 12;
    private const decimal SavedLimit = 300.5m;

    [Trait("Case", "CP-PRE-01")]
    [Fact]
    public async Task SaveChangesAsync_Budget_ReadsYearMonthLimitAndCategoryUnchanged()
    {
        await using var factory = new SilvernApiFactory();
        int budgetId;
        int categoryId;
        await using (var writeScope = factory.Services.CreateAsyncScope())
        {
            var context = writeScope.ServiceProvider.GetRequiredService<AppDbContext>();
            var unitOfWork = writeScope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var user = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
            context.Users.Add(user);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            var category = new Category(FoodName, user.Id);
            context.Categories.Add(category);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            var budget = new Budget(SavedYear, SavedMonth, SavedLimit, category, user.Id);
            context.Budgets.Add(budget);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            budgetId = budget.Id;
            categoryId = category.Id;
        }

        await using var readScope = factory.Services.CreateAsyncScope();
        var readContext = readScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await readContext.Budgets
            .AsNoTracking()
            .Include(budget => budget.Category)
            .SingleAsync(budget => budget.Id == budgetId, TestContext.Current.CancellationToken);

        saved.Year.ShouldBe(SavedYear);
        saved.Month.ShouldBe(SavedMonth);
        saved.LimitAmount.ShouldBe(SavedLimit);
        saved.CategoryId.ShouldBe(categoryId);
        saved.Category.Name.ShouldBe(FoodName);
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task SaveChangesAsync_BudgetsWithSameCategoryYearAndMonth_ThrowsConflictException()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var user = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
        context.Users.Add(user);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        var category = new Category(FoodName, user.Id);
        context.Categories.Add(category);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Budgets.Add(new Budget(SavedYear, SavedMonth, SavedLimit, category, user.Id));
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Budgets.Add(new Budget(SavedYear, SavedMonth, 100m, category, user.Id));

        var exception = await Should.ThrowAsync<ConflictException>(
            () => unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken));

        exception.Message.ShouldBe("Ya existe un registro con esos datos");
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task SaveChangesAsync_SameYearAndMonthInDifferentCategories_SavesBoth()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var user = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
        context.Users.Add(user);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        var food = new Category(FoodName, user.Id);
        var transport = new Category(TransportName, user.Id);
        context.Categories.AddRange(food, transport);
        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.Budgets.Add(new Budget(SavedYear, SavedMonth, SavedLimit, food, user.Id));
        context.Budgets.Add(new Budget(SavedYear, SavedMonth, SavedLimit, transport, user.Id));

        await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);

        (await context.Budgets.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(2);
    }
}
