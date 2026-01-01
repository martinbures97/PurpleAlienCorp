using Microsoft.Extensions.DependencyInjection;
using PurpleAlienCorp.Shared.Application;

namespace PurpleAlienCorp.Shared.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUtcClock(this IServiceCollection services)
    {
        services.AddSingleton<IClock, UtcClock>();
        
        return services;
    }
}