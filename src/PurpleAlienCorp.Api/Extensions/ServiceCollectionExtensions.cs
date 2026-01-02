using System.Reflection;
using Asp.Versioning;
using Microsoft.Extensions.Options;
using PurpleAlienCorp.Api.Options;
using PurpleAlienCorp.Catalog.Application;
using PurpleAlienCorp.Catalog.Infrastructure.Database;
using PurpleAlienCorp.Shared.Infrastructure;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PurpleAlienCorp.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCustomApiVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }
    
    public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(o =>
        {
            var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var path = Path.Combine(AppContext.BaseDirectory, xml);
            o.IncludeXmlComments(path, includeControllerXmlComments: true);
        });
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        var apiAssembly = typeof(Program).Assembly;
        
        services.AddAutoMapper(cfg =>
            cfg.AddMaps(apiAssembly));

        services.AddUtcClock();

        return services;
    }

    public static IServiceCollection AddCatalogModule(this IServiceCollection services, IConfiguration configuration)
    {
        var catalogAssembly = typeof(CatalogModule).Assembly;
        
        services.AddCatalogDatabase(configuration);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(catalogAssembly));

        services.AddAutoMapper(cfg =>
            cfg.AddMaps(catalogAssembly));
        
        return services;
    }
}