using Microsoft.Extensions.DependencyInjection;
using PurpleAlienCorp.Shared.Infrastructure;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

public static class HealthChecksBuilderExtensions
{
    public static IHealthChecksBuilder AddCatalogDbHealthCheck(this IHealthChecksBuilder builder)
    {
        builder.AddCheck<DbContextHealthCheck<CatalogDbContext>>(
            "catalog-db",
            tags: ["db"]);

        return builder;
    }
}