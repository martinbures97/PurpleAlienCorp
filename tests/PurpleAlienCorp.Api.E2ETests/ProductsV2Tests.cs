using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using PurpleAlienCorp.ApiClient.V2;

namespace PurpleAlienCorp.Api.E2ETests;

[Collection("api")]
public sealed class ProductsV2Tests
{
    private readonly ApiTestFixture _fixture;
    private readonly PurpleAlienCorpClient _client;
    
    public ProductsV2Tests(ApiTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Services.GetRequiredService<PurpleAlienCorpClient>();
    }

    [Fact]
    public async Task GetProducts_WhenValidInput_ReturnsProducts()
    {
        var products = await _client.ProductsAsync(1, 10);

        products.Should().NotBeNull();
        products.Items.Should().NotBeNullOrEmpty();
    }
}