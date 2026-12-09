using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.DTOs.Request.Expenses;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Domain.Enums;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class ExpenseRepositoryTests
{
    private const decimal DemoAmount = 10m;
    private const string FoodName = "Comida";
    private const string TransportName = "Transporte";

    private static readonly DateOnly FirstDay = new(2026, 12, 1);
    private static readonly DateOnly SecondDay = new(2026, 12, 2);
    private static readonly DateOnly ThirdDay = new(2026, 12, 3);
    private static readonly DateOnly PreviousMonthLastDay = new(2026, 11, 30);
    private static readonly DateOnly MonthLastDay = new(2026, 12, 31);
    private static readonly DateOnly NextMonthFirstDay = new(2027, 1, 1);

    [Trait("Case", "CP-GAS-06")]
    [Fact]
    public async Task GetPagedAsync_DateRange_IncludesBothEnds()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay, SecondDay, ThirdDay);
        var filter = new ExpenseFilterRequest { From = FirstDay, To = SecondDay };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(2);
        items.Select(expense => expense.Date).ShouldBe([SecondDay, FirstDay]);
    }

    [Trait("Case", "CP-GAS-07")]
    [Fact]
    public async Task GetPagedAsync_CombinedFilters_ReturnsOnlyMatchingExpenses()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var transport = await AddCategoryAsync(seed, user, TransportName);
        await AddExpensesAsync(seed, user, food, PaymentMethod.Card, SecondDay);
        await AddExpensesAsync(seed, user, food, PaymentMethod.Cash, SecondDay);
        await AddExpensesAsync(seed, user, transport, PaymentMethod.Card, SecondDay);
        await AddExpensesAsync(seed, user, food, PaymentMethod.Card, ThirdDay);
        var filter = new ExpenseFilterRequest
        {
            From = FirstDay,
            To = SecondDay,
            CategoryId = food.Id,
            PaymentMethod = PaymentMethod.Card
        };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(1);
        var expense = items.ShouldHaveSingleItem();
        expense.CategoryId.ShouldBe(food.Id);
        expense.PaymentMethod.ShouldBe(PaymentMethod.Card);
        expense.Date.ShouldBe(SecondDay);
        expense.Category.Name.ShouldBe(FoodName);
    }

    [Trait("Case", "CP-GAS-09")]
    [Fact]
    public async Task GetPagedAsync_NoFilters_OrdersByDateDescendingThenIdDescending()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        var oldest = (await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay)).Single();
        var sameDayFirst = (await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, ThirdDay)).Single();
        var sameDaySecond = (await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, ThirdDay)).Single();

        var (items, _) = await seed.Repository.GetPagedAsync(user.Id, new ExpenseFilterRequest(), TestContext.Current.CancellationToken);

        items.Select(expense => expense.Id).ShouldBe([sameDaySecond.Id, sameDayFirst.Id, oldest.Id]);
    }

    [Trait("Case", "CP-GAS-09")]
    [Fact]
    public async Task GetPagedAsync_SecondPage_SkipsPreviousItemsAndKeepsTotalCount()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay, SecondDay, ThirdDay);
        var filter = new ExpenseFilterRequest { Page = 2, PageSize = 2 };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(3);
        items.Select(expense => expense.Date).ShouldBe([FirstDay]);
    }

    [Fact]
    public async Task GetPagedAsync_OtherUsersExpenses_NeverReturnsThem()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        var otherCategory = await AddCategoryAsync(seed, otherUser, FoodName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay);
        await AddExpensesAsync(seed, otherUser, otherCategory, PaymentMethod.Cash, FirstDay, SecondDay);

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, new ExpenseFilterRequest(), TestContext.Current.CancellationToken);

        totalCount.ShouldBe(1);
        items.ShouldAllBe(expense => expense.UserId == user.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ExpenseOfOtherUser_ReturnsNull()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        var expense = (await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay)).Single();

        var found = await seed.Repository.GetByIdAsync(otherUser.Id, expense.Id, TestContext.Current.CancellationToken);

        found.ShouldBeNull();
    }

    [Fact]
    public async Task ExistsByCategoryAsync_CategoryWithExpensesOfOtherUser_ReturnsFalse()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay);

        var ownerExists = await seed.Repository.ExistsByCategoryAsync(user.Id, category.Id, TestContext.Current.CancellationToken);
        var otherExists = await seed.Repository.ExistsByCategoryAsync(otherUser.Id, category.Id, TestContext.Current.CancellationToken);

        ownerExists.ShouldBeTrue();
        otherExists.ShouldBeFalse();
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByPeriodAsync_MonthBoundaries_IncludesFirstAndLastDayOnly()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, PreviousMonthLastDay, FirstDay, MonthLastDay, NextMonthFirstDay);

        var items = await seed.Repository.GetByPeriodAsync(user.Id, FirstDay, MonthLastDay, TestContext.Current.CancellationToken);

        items.Select(expense => expense.Date).ShouldBe([FirstDay, MonthLastDay], ignoreOrder: true);
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByPeriodAsync_ExpensesOfOtherUser_AreNotReturned()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var category = await AddCategoryAsync(seed, user, FoodName);
        var otherCategory = await AddCategoryAsync(seed, otherUser, TransportName);
        await AddExpensesAsync(seed, user, category, PaymentMethod.Cash, FirstDay);
        await AddExpensesAsync(seed, otherUser, otherCategory, PaymentMethod.Cash, FirstDay);

        var items = await seed.Repository.GetByPeriodAsync(user.Id, FirstDay, MonthLastDay, TestContext.Current.CancellationToken);

        var expense = items.ShouldHaveSingleItem();
        expense.UserId.ShouldBe(user.Id);
        expense.Category.Name.ShouldBe(FoodName);
    }

    private static SeedContext CreateSeed(AsyncServiceScope scope)
    {
        var provider = scope.ServiceProvider;
        return new SeedContext(
            provider.GetRequiredService<AppDbContext>(),
            provider.GetRequiredService<IUnitOfWork>(),
            provider.GetRequiredService<IExpenseRepository>());
    }

    private static async Task<User> AddUserAsync(SeedContext seed, string email, string name)
    {
        var user = new User(name, email, "hash");
        seed.Context.Users.Add(user);
        await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        return user;
    }

    private static async Task<Category> AddCategoryAsync(SeedContext seed, User user, string name)
    {
        var category = new Category(name, user.Id);
        seed.Context.Categories.Add(category);
        await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        return category;
    }

    private static async Task<List<Expense>> AddExpensesAsync(
        SeedContext seed,
        User user,
        Category category,
        PaymentMethod paymentMethod,
        params DateOnly[] dates)
    {
        var expenses = new List<Expense>();
        foreach (var date in dates)
        {
            var expense = new Expense(DemoAmount, date, null, paymentMethod, category, user.Id);
            await seed.Repository.AddAsync(expense, TestContext.Current.CancellationToken);
            await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            expenses.Add(expense);
        }

        return expenses;
    }

    private sealed record SeedContext(AppDbContext Context, IUnitOfWork UnitOfWork, IExpenseRepository Repository);
}
