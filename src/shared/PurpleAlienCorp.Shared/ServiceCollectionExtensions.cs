using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PurpleAlienCorp.Shared;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        bool validateOnStart = true)
        where TOptions : class, IOptionsBase
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(TOptions.ConfigSectionName);
        var builder = services.AddOptions<TOptions>()
            .Bind(section)
            .ValidateDataAnnotations();
        if (validateOnStart)
        {
            builder.ValidateOnStart();
        }

        return services;
    }
}