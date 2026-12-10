using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class ExpensePersistenceTests
{
    private const string FoodName = "Comida";
    private const decimal SavedAmount = 12.34m;
    private const string SavedDescription = "Almuerzo";

    private static readonly DateOnly SavedDate = new(2026, 12, 5);

    [Fact]
    public async Task SaveChangesAsync_Expense_ReadsAmountAndDateUnchanged()
    {
        await using var factory = new SilvernApiFactory();
        int expenseId;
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
            var expense = new Expense(SavedAmount, SavedDate, SavedDescription, PaymentMethod.Card, category, user.Id);
            context.Expenses.Add(expense);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            expenseId = expense.Id;
        }

        await using var readScope = factory.Services.CreateAsyncScope();
        var readContext = readScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await readContext.Expenses
            .AsNoTracking()
            .SingleAsync(expense => expense.Id == expenseId, TestContext.Current.CancellationToken);

        saved.Amount.ShouldBe(SavedAmount);
        saved.Date.ShouldBe(SavedDate);
        saved.Description.ShouldBe(SavedDescription);
        saved.PaymentMethod.ShouldBe(PaymentMethod.Card);
    }

    [Trait("Case", "CP-CAT-07")]
    [Fact]
    public async Task SaveChangesAsync_DeletingCategoryWithExpenses_ThrowsDbUpdateException()
    {
        await using var factory = new SilvernApiFactory();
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
            context.Expenses.Add(new Expense(SavedAmount, SavedDate, null, PaymentMethod.Cash, category, user.Id));
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            categoryId = category.Id;
        }

        // Un contexto nuevo no rastrea el gasto, asi que el rechazo viene de la base y no de EF Core
        await using var deleteScope = factory.Services.CreateAsyncScope();
        var deleteContext = deleteScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var deleteUnitOfWork = deleteScope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var stored = await deleteContext.Categories
            .SingleAsync(category => category.Id == categoryId, TestContext.Current.CancellationToken);
        deleteContext.Categories.Remove(stored);

        await Should.ThrowAsync<DbUpdateException>(
            () => deleteUnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken));
    }
}
