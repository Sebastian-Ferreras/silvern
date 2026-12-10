using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Interfaces.Security;
using Silvern.Infrastructure.Persistence;
using Silvern.Infrastructure.Persistence.Seed;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class DemoDataSeederTests
{
    private const int SeededMonths = 2;
    private const int CategoriesPerUser = 5;

    private static readonly DateTimeOffset FixedNow = new(2026, 12, 8, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeZoneInfo UtcMinusFour =
        TimeZoneInfo.CreateCustomTimeZone("UTC-04", TimeSpan.FromHours(-4), "UTC-04", "UTC-04");

    [Fact]
    public async Task SeedAsync_EmptyDatabase_CreatesDemoUserWithLoginablePassword()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();

        await CreateSeeder(scope).SeedAsync(TestContext.Current.CancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await context.Users.SingleAsync(TestContext.Current.CancellationToken);
        user.Email.ShouldBe(AuthTestHelper.DemoEmail);
        scope.ServiceProvider.GetRequiredService<IPasswordHasher>()
            .Verify(AuthTestHelper.DemoPassword, user.PasswordHash).ShouldBeTrue();
    }

    [Fact]
    public async Task SeedAsync_EmptyDatabase_CreatesDataForTheLastTwoMonths()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();

        await CreateSeeder(scope).SeedAsync(TestContext.Current.CancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var months = new[] { (2026, 12), (2026, 11) };
        (await context.Categories.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(CategoriesPerUser);
        (await context.Expenses.Select(expense => new { expense.Date.Year, expense.Date.Month }).Distinct()
            .ToListAsync(TestContext.Current.CancellationToken))
            .Select(period => (period.Year, period.Month)).ShouldBe(months, ignoreOrder: true);
        (await context.Incomes.Select(income => new { income.Date.Year, income.Date.Month }).Distinct()
            .ToListAsync(TestContext.Current.CancellationToken))
            .Select(period => (period.Year, period.Month)).ShouldBe(months, ignoreOrder: true);
        (await context.Budgets.Select(budget => budget.Month).Distinct()
            .CountAsync(TestContext.Current.CancellationToken)).ShouldBe(SeededMonths);
    }

    [Fact]
    public async Task SeedAsync_CurrentMonth_HasAtLeastOneExceededBudget()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();

        await CreateSeeder(scope).SeedAsync(TestContext.Current.CancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var budgets = await context.Budgets.Where(budget => budget.Year == 2026 && budget.Month == 12)
            .ToListAsync(TestContext.Current.CancellationToken);
        var expenses = await context.Expenses.Where(expense => expense.Date.Year == 2026 && expense.Date.Month == 12)
            .ToListAsync(TestContext.Current.CancellationToken);
        budgets.ShouldContain(budget =>
            expenses.Where(expense => expense.CategoryId == budget.CategoryId).Sum(expense => expense.Amount) > budget.LimitAmount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    public async Task SeedAsync_EarlyInMonth_DoesNotCreateFutureMovements(int day)
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var today = new DateOnly(2026, 12, day);

        await CreateSeeder(scope, new DateTimeOffset(2026, 12, day, 12, 0, 0, TimeSpan.Zero))
            .SeedAsync(TestContext.Current.CancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await context.Expenses.AnyAsync(expense => expense.Date > today, TestContext.Current.CancellationToken)).ShouldBeFalse();
        (await context.Incomes.AnyAsync(income => income.Date > today, TestContext.Current.CancellationToken)).ShouldBeFalse();
    }

    [Fact]
    public async Task SeedAsync_LocalDayBehindUtc_UsesLocalDate()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var localToday = new DateOnly(2026, 12, 8);

        await CreateSeeder(scope, new DateTimeOffset(2026, 12, 9, 2, 30, 0, TimeSpan.Zero), UtcMinusFour)
            .SeedAsync(TestContext.Current.CancellationToken);

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await context.Expenses.AnyAsync(expense => expense.Date > localToday, TestContext.Current.CancellationToken)).ShouldBeFalse();
        (await context.Incomes.AnyAsync(income => income.Date > localToday, TestContext.Current.CancellationToken)).ShouldBeFalse();
        (await context.Expenses.AnyAsync(expense => expense.Date == localToday, TestContext.Current.CancellationToken)).ShouldBeTrue();
    }

    [Fact]
    public async Task SeedAsync_SecondRun_DoesNotDuplicateData()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();
        var seeder = CreateSeeder(scope);
        await seeder.SeedAsync(TestContext.Current.CancellationToken);
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var expenses = await context.Expenses.CountAsync(TestContext.Current.CancellationToken);

        await seeder.SeedAsync(TestContext.Current.CancellationToken);

        (await context.Users.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(1);
        (await context.Categories.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(CategoriesPerUser);
        (await context.Expenses.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(expenses);
    }

    [Fact]
    public async Task InitializeAsync_SeedDisabled_DoesNotSeed()
    {
        await using var factory = new SilvernApiFactory();
        await using var scope = factory.Services.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await context.Users.CountAsync(TestContext.Current.CancellationToken)).ShouldBe(0);
    }

    [Fact]
    public async Task InitializeAsync_SeedEnabled_SeedsOnStartup()
    {
        await using var baseFactory = new SilvernApiFactory();
        await using var factory = baseFactory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Seed:Enabled"] = "true" })));
        await using var scope = factory.Services.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await context.Users.SingleAsync(TestContext.Current.CancellationToken)).Email.ShouldBe(AuthTestHelper.DemoEmail);
    }

    private static DemoDataSeeder CreateSeeder(AsyncServiceScope scope)
    {
        return CreateSeeder(scope, FixedNow);
    }

    private static DemoDataSeeder CreateSeeder(AsyncServiceScope scope, DateTimeOffset now, TimeZoneInfo? localTimeZone = null)
    {
        return new DemoDataSeeder(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
            new FixedTimeProvider(now, localTimeZone ?? TimeZoneInfo.Utc));
    }

    // Zona fija para que el dia local no dependa de la maquina que corre las pruebas
    private sealed class FixedTimeProvider(DateTimeOffset now, TimeZoneInfo localTimeZone) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;

        public override TimeZoneInfo LocalTimeZone => localTimeZone;
    }
}
