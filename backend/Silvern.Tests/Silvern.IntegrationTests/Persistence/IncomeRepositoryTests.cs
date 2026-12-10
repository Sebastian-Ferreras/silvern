using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.DTOs.Request.Incomes;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class IncomeRepositoryTests
{
    private const decimal DemoAmount = 10m;
    private const string DemoSource = "Salario";

    private static readonly DateOnly FirstDay = new(2026, 12, 1);
    private static readonly DateOnly SecondDay = new(2026, 12, 2);
    private static readonly DateOnly ThirdDay = new(2026, 12, 3);
    private static readonly DateOnly PreviousMonthLastDay = new(2026, 11, 30);
    private static readonly DateOnly MonthLastDay = new(2026, 12, 31);
    private static readonly DateOnly NextMonthFirstDay = new(2027, 1, 1);

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPagedAsync_DateRange_IncludesBothEnds()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        await AddIncomesAsync(seed, user, FirstDay, SecondDay, ThirdDay);
        var filter = new IncomeFilterRequest { From = FirstDay, To = SecondDay };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(2);
        items.Select(income => income.Date).ShouldBe([SecondDay, FirstDay]);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPagedAsync_NoFilters_OrdersByDateDescendingThenIdDescending()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var oldest = (await AddIncomesAsync(seed, user, FirstDay)).Single();
        var sameDayFirst = (await AddIncomesAsync(seed, user, ThirdDay)).Single();
        var sameDaySecond = (await AddIncomesAsync(seed, user, ThirdDay)).Single();

        var (items, _) = await seed.Repository.GetPagedAsync(user.Id, new IncomeFilterRequest(), TestContext.Current.CancellationToken);

        items.Select(income => income.Id).ShouldBe([sameDaySecond.Id, sameDayFirst.Id, oldest.Id]);
    }

    [Trait("Case", "CP-ING-04")]
    [Fact]
    public async Task GetPagedAsync_SecondPage_SkipsPreviousItemsAndKeepsTotalCount()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        await AddIncomesAsync(seed, user, FirstDay, SecondDay, ThirdDay);
        var filter = new IncomeFilterRequest { Page = 2, PageSize = 2 };

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, filter, TestContext.Current.CancellationToken);

        totalCount.ShouldBe(3);
        items.Select(income => income.Date).ShouldBe([FirstDay]);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetPagedAsync_OtherUsersIncomes_NeverReturnsThem()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        await AddIncomesAsync(seed, user, FirstDay);
        await AddIncomesAsync(seed, otherUser, FirstDay, SecondDay);

        var (items, totalCount) = await seed.Repository.GetPagedAsync(user.Id, new IncomeFilterRequest(), TestContext.Current.CancellationToken);

        totalCount.ShouldBe(1);
        items.ShouldAllBe(income => income.UserId == user.Id);
    }

    [Trait("Case", "CP-ING-05")]
    [Fact]
    public async Task GetByIdAsync_IncomeOfOtherUser_ReturnsNull()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        var income = (await AddIncomesAsync(seed, user, FirstDay)).Single();

        var found = await seed.Repository.GetByIdAsync(otherUser.Id, income.Id, TestContext.Current.CancellationToken);

        found.ShouldBeNull();
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByPeriodAsync_MonthBoundaries_IncludesFirstAndLastDayOnly()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        await AddIncomesAsync(seed, user, PreviousMonthLastDay, FirstDay, MonthLastDay, NextMonthFirstDay);

        var items = await seed.Repository.GetByPeriodAsync(user.Id, FirstDay, MonthLastDay, TestContext.Current.CancellationToken);

        items.Select(income => income.Date).ShouldBe([FirstDay, MonthLastDay], ignoreOrder: true);
    }

    [Trait("Case", "CP-RES-03")]
    [Fact]
    public async Task GetByPeriodAsync_IncomesOfOtherUser_AreNotReturned()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seed = CreateSeed(scope);
        var user = await AddUserAsync(seed, AuthTestHelper.DemoEmail, AuthTestHelper.DemoName);
        var otherUser = await AddUserAsync(seed, AuthTestHelper.OtherDemoEmail, AuthTestHelper.OtherDemoName);
        await AddIncomesAsync(seed, user, FirstDay);
        await AddIncomesAsync(seed, otherUser, FirstDay);

        var items = await seed.Repository.GetByPeriodAsync(user.Id, FirstDay, MonthLastDay, TestContext.Current.CancellationToken);

        items.ShouldHaveSingleItem().UserId.ShouldBe(user.Id);
    }

    private static SeedContext CreateSeed(AsyncServiceScope scope)
    {
        var provider = scope.ServiceProvider;
        return new SeedContext(
            provider.GetRequiredService<AppDbContext>(),
            provider.GetRequiredService<IUnitOfWork>(),
            provider.GetRequiredService<IIncomeRepository>());
    }

    private static async Task<User> AddUserAsync(SeedContext seed, string email, string name)
    {
        var user = new User(name, email, "hash");
        seed.Context.Users.Add(user);
        await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
        return user;
    }

    private static async Task<List<Income>> AddIncomesAsync(SeedContext seed, User user, params DateOnly[] dates)
    {
        var incomes = new List<Income>();
        foreach (var date in dates)
        {
            var income = new Income(DemoAmount, date, DemoSource, null, user.Id);
            await seed.Repository.AddAsync(income, TestContext.Current.CancellationToken);
            await seed.UnitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            incomes.Add(income);
        }

        return incomes;
    }

    private sealed record SeedContext(AppDbContext Context, IUnitOfWork UnitOfWork, IIncomeRepository Repository);
}
