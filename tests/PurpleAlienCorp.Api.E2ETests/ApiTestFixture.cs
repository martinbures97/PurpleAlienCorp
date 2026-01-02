using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PurpleAlienCorp.ApiClient;

namespace PurpleAlienCorp.Api.E2ETests;

public sealed class ApiTestFixture : IAsyncLifetime
{
    public IServiceProvider Services { get; private set; } = null!;
    public IConfiguration Configuration { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Test.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var services = new ServiceCollection();

        services.AddSingleton(Configuration);

        services.AddPurpleAlienCorpApiClients(Configuration);

        Services = services.BuildServiceProvider();
        
        var options = Services.GetRequiredService<IOptions<PurpleAlienCorpClientOptions>>();

        await WaitForApiAsync(options.Value);
    }

    private static async Task WaitForApiAsync(PurpleAlienCorpClientOptions options)
    {
        using var http = new HttpClient();
        http.BaseAddress = new Uri(options.BaseUrl);

        for (var i = 0; i < 30; i++)
        {
            try
            {
                var response = await http.GetAsync("/health");
                if (response.IsSuccessStatusCode)
                    return;
            }
            catch { }

            await Task.Delay(1000);
        }

        throw new TimeoutException("API did not become healthy.");
    }

    public Task DisposeAsync() => Task.CompletedTask;
}