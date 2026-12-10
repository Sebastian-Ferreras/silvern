using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Silvern.Application.Interfaces.Security;

namespace Silvern.Infrastructure.Persistence.Seed;

public static class DbInitializer
{
    private const string SeedEnabledKey = "Seed:Enabled";

    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync(cancellationToken);

        if (provider.GetRequiredService<IConfiguration>().GetValue<bool>(SeedEnabledKey))
        {
            var seeder = new DemoDataSeeder(
                context,
                provider.GetRequiredService<IPasswordHasher>(),
                provider.GetRequiredService<TimeProvider>());

            await seeder.SeedAsync(cancellationToken);
        }
    }
}
