using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Silvern.Application.Interfaces.Repositories;
using Silvern.Domain.Entities;
using Silvern.Infrastructure.Persistence;
using Silvern.IntegrationTests.Support;

namespace Silvern.IntegrationTests.Persistence;

public class IncomePersistenceTests
{
    private const decimal SavedAmount = 1234.56m;
    private const string SavedSource = "Salario";
    private const string SavedDescription = "Pago mensual";

    private static readonly DateOnly SavedDate = new(2026, 12, 5);

    [Fact]
    public async Task SaveChangesAsync_Income_ReadsAmountDateAndSourceUnchanged()
    {
        await using var factory = new SilvernApiFactory();
        int incomeId;
        await using (var writeScope = factory.Services.CreateAsyncScope())
        {
            var context = writeScope.ServiceProvider.GetRequiredService<AppDbContext>();
            var unitOfWork = writeScope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var user = new User(AuthTestHelper.DemoName, AuthTestHelper.DemoEmail, "hash-a");
            context.Users.Add(user);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            var income = new Income(SavedAmount, SavedDate, SavedSource, SavedDescription, user.Id);
            context.Incomes.Add(income);
            await unitOfWork.SaveChangesAsync(TestContext.Current.CancellationToken);
            incomeId = income.Id;
        }

        await using var readScope = factory.Services.CreateAsyncScope();
        var readContext = readScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await readContext.Incomes
            .AsNoTracking()
            .SingleAsync(income => income.Id == incomeId, TestContext.Current.CancellationToken);

        saved.Amount.ShouldBe(SavedAmount);
        saved.Date.ShouldBe(SavedDate);
        saved.Source.ShouldBe(SavedSource);
        saved.Description.ShouldBe(SavedDescription);
    }
}
