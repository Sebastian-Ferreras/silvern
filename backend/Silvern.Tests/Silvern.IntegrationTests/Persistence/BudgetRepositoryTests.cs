using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.DTOs.Request.Budgets;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class BudgetRepositoryTests
{
    private const decimal DemoLimit = 100m;
    private const string FoodName = "Comida";
    private const string TransportName = "Transporte";
    private const int CurrentYear = 2026;
    private const int PreviousYear = 2025;
    private const int December = 12;
    private const int November = 11;
    private const int UnusedId = 9999;

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPagedAsync_YearAndMonth_ReturnsOnlyThatMonth()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, user, food, CurrentYear, November);
        await AddBudgetAsync(seed, user, food, PreviousYear, December);
        var filter = new BudgetFilterRequest { Year = CurrentYear, Month = December };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(1);
        items.Single().Year.ShouldBe(CurrentYear);
        items.Single().Month.ShouldBe(December);
        items.Single().Category.Name.ShouldBe(FoodName);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPagedAsync_OnlyYear_ReturnsAllMonthsOfThatYear()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, user, food, CurrentYear, November);
        await AddBudgetAsync(seed, user, food, PreviousYear, December);
        var filter = new BudgetFilterRequest { Year = CurrentYear };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(2);
        items.ShouldAllBe(budget => budget.Year == CurrentYear);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPagedAsync_OnlyMonth_ReturnsThatMonthOfAllYears()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, user, food, CurrentYear, November);
        await AddBudgetAsync(seed, user, food, PreviousYear, December);
        var filter = new BudgetFilterRequest { Month = December };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(2);
        items.ShouldAllBe(budget => budget.Month == December);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPagedAsync_NoFilters_OrdersByYearMonthDescendingThenCategoryName()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var transport = await AddCategoryAsync(seed, user, TransportName);
        var previousYear = await AddBudgetAsync(seed, user, food, PreviousYear, December);
        var transportBudget = await AddBudgetAsync(seed, user, transport, CurrentYear, December);
        var earlierMonth = await AddBudgetAsync(seed, user, food, CurrentYear, November);
        var foodBudget = await AddBudgetAsync(seed, user, food, CurrentYear, December);

        var (items, _) = await seed.Repository.GetPagedAsync(user.Id, new BudgetFilterRequest(), TestContext.Current.CancellationToken);

        items.Select(budget => budget.Id).ShouldBe([foodBudget.Id, transportBudget.Id, earlierMonth.Id, previousYear.Id]);
    }

    [Trait("Case", "CP-PRE-04")]
    [Fact]
    public async Task GetPagedAsync_SecondPage_SkipsPreviousItemsAndKeepsTotalCount()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, user, food, CurrentYear, November);
        var oldest = await AddBudgetAsync(seed, user, food, PreviousYear, December);
        var filter = new BudgetFilterRequest { Page = 2, PageSize = 2 };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(3);
        items.Select(budget => budget.Id).ShouldBe([oldest.Id]);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetPagedAsync_OtherUsersBudgets_NeverReturnsThem()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var otherFood = await AddCategoryAsync(seed, otherUser, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, otherUser, otherFood, CurrentYear, December);
        await AddBudgetAsync(seed, otherUser, otherFood, CurrentYear, November);

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, new BudgetFilterRequest(), TestContext.Current.CancellationToken);

        totalCount.ShouldBe(1);
        items.ShouldAllBe(budget => budget.UserId == user.Id);
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task GetByIdAsync_BudgetOfOtherUser_ReturnsNull()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var budget = await AddBudgetAsync(seed, user, food, CurrentYear, December);

        var found = await seed.Repository.GetByIdAsync(otherUser.Id, budget.Id, TestContext.Current.CancellationToken);

        found.ShouldBeNull();
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task ExistsAsync_SameCombination_ReturnsTrueUnlessExcludingItself()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var budget = await AddBudgetAsync(seed, user, food, CurrentYear, December);
        var cancellationToken = TestContext.Current.CancellationToken;

        var withoutExclusion = await seed.Repository.ExistsAsync(user.Id, food.Id, CurrentYear, December, null, cancellationToken);
        var excludingItself = await seed.Repository.ExistsAsync(user.Id, food.Id, CurrentYear, December, budget.Id, cancellationToken);
        var excludingOther = await seed.Repository.ExistsAsync(user.Id, food.Id, CurrentYear, December, UnusedId, cancellationToken);

        withoutExclusion.ShouldBeTrue();
        excludingItself.ShouldBeFalse();
        excludingOther.ShouldBeTrue();
    }

    [Trait("Case", "CP-PRE-02")]
    [Fact]
    public async Task ExistsAsync_DifferentCategoryYearOrMonth_ReturnsFalse()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var transport = await AddCategoryAsync(seed, user, TransportName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        var cancellationToken = TestContext.Current.CancellationToken;

        (await seed.Repository.ExistsAsync(user.Id, transport.Id, CurrentYear, December, null, cancellationToken)).ShouldBeFalse();
        (await seed.Repository.ExistsAsync(user.Id, food.Id, PreviousYear, December, null, cancellationToken)).ShouldBeFalse();
        (await seed.Repository.ExistsAsync(user.Id, food.Id, CurrentYear, November, null, cancellationToken)).ShouldBeFalse();
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task ExistsAsync_CombinationOfOtherUser_ReturnsFalse()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);

        var exists = await seed.Repository.ExistsAsync(otherUser.Id, food.Id, CurrentYear, December, null, TestContext.Current.CancellationToken);

        exists.ShouldBeFalse();
    }

    [Trait("Case", "CP-PRE-06")]
    [Fact]
    public async Task ExistsByCategoryAsync_CategoryWithBudget_ReturnsTrueOnlyForItsOwner()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var transport = await AddCategoryAsync(seed, user, TransportName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        var cancellationToken = TestContext.Current.CancellationToken;

        (await seed.Repository.ExistsByCategoryAsync(user.Id, food.Id, cancellationToken)).ShouldBeTrue();
        (await seed.Repository.ExistsByCategoryAsync(user.Id, transport.Id, cancellationToken)).ShouldBeFalse();
        (await seed.Repository.ExistsByCategoryAsync(otherUser.Id, food.Id, cancellationToken)).ShouldBeFalse();
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByMonthAsync_YearAndMonth_ReturnsOnlyThatMonthWithCategory()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, user, food, CurrentYear, November);
        await AddBudgetAsync(seed, user, food, PreviousYear, December);

        var items = await seed.Repository.GetByMonthAsync(user.Id, CurrentYear, December, TestContext.Current.CancellationToken);

        var budget = items.ShouldHaveSingleItem();
        budget.Year.ShouldBe(CurrentYear);
        budget.Month.ShouldBe(December);
        budget.Category.Name.ShouldBe(FoodName);
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByMonthAsync_BudgetsOfOtherUser_AreNotReturned()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var food = await AddCategoryAsync(seed, user, FoodName);
        var otherFood = await AddCategoryAsync(seed, otherUser, FoodName);
        await AddBudgetAsync(seed, user, food, CurrentYear, December);
        await AddBudgetAsync(seed, otherUser, otherFood, CurrentYear, December);

        var items = await seed.Repository.GetByMonthAsync(user.Id, CurrentYear, December, TestContext.Current.CancellationToken);

        items.ShouldHaveSingleItem().UserId.ShouldBe(user.Id);
    }

    private static SeedContext CreateSeed(AsyncServiceScope scope)
    {
        var provider = scope.ServiceProvider;
        return new SeedContext(
            provider.GetRequiredService<AppDbContext>(),
            provider.GetRequiredService<IUnitOfWork>(),
            provider.GetRequiredService<IBudgetRepository>());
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

    private static async Task<Budget> AddBudgetAsync(SeedContext seed, User user, Category category, int year, int month)
    {
        var budget = new Budget(year, month, DemoLimit, category, user.Id);
        await seed.Repository.AddAsync(budget, TestContext.Current.CancellationToken);
        await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        return budget;
    }

    private sealed record SeedContext(AppDbContext Context, IUnitOfWork UnitOfWork, IBudgetRepository Repository);
}
