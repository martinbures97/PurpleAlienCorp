using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PurpleAlienCorp.ApiClient.V1;
using PurpleAlienCorp.Shared;

namespace PurpleAlienCorp.ApiClient;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPurpleAlienCorpApiClients(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddValidatedOptions<PurpleAlienCorpClientOptions>(configuration);

        services.AddHttpClient("PurpleAlienCorp.V1", (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<PurpleAlienCorpClientOptions>>();
            client.BaseAddress = new Uri(options.Value.BaseUrl);
        });

        services.AddHttpClient("PurpleAlienCorp.V2", (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<PurpleAlienCorpClientOptions>>();
            client.BaseAddress = new Uri(options.Value.BaseUrl);
        });

        services.AddTransient<PurpleAlienCorpClient>(sp =>
        {
            var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient("PurpleAlienCorp.V1");
            return new PurpleAlienCorpClient(http);
        });

        services.AddTransient<V2.PurpleAlienCorpClient>(sp =>
        {
            var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient("PurpleAlienCorp.V2");
            return new V2.PurpleAlienCorpClient(http);
        });

        return services;
    }
}