using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

public static class DatabaseMigrationExtensions
{
    public static async Task ApplyCatalogMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await db.Database.MigrateAsync();
    }

    public static async Task SeedCatalogDatabase(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        await scope.ServiceProvider
            .GetRequiredService<IProductSeeder>()
            .Seed(200);
    }
}