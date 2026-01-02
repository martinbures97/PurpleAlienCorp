using PurpleAlienCorp.Catalog.Infrastructure.Database;

namespace PurpleAlienCorp.Api.Extensions;

public static class DatabaseExtensions
{
    public static async Task ApplyMigrations(this IServiceProvider services)
    {
        await services.ApplyCatalogMigrations();
    }

    public static async Task SeedDatabase(this IServiceProvider services)
    {
        await services.SeedCatalogDatabase();
    }
}