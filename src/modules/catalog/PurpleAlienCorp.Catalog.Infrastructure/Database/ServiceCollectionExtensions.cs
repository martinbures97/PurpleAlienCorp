using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Catalog.Infrastructure.Database.Repositories;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCatalogDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CatalogDbConnection");
        
        services.AddDbContext<CatalogDbContext>(
            options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sql => sql.EnableRetryOnFailure(3));
            },
            contextLifetime: ServiceLifetime.Scoped,
            optionsLifetime: ServiceLifetime.Singleton);

        services.AddDbContextFactory<CatalogDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<ICatalogQueryService, CatalogQueryService>();
        services.AddScoped<ICatalogUnitOfWork, CatalogUnitOfWork>();

        services.AddScoped<IProductReadService, ProductReadService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductSeeder, ProductSeeder>();

        return services;
    }
}