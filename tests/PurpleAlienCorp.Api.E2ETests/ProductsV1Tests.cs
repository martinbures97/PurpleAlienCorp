using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using PurpleAlienCorp.ApiClient.V1;

namespace PurpleAlienCorp.Api.E2ETests;

[Collection("api")]
public sealed class ProductsV1Tests
{
    private readonly ApiTestFixture _fixture;
    private readonly PurpleAlienCorpClient _client;
    
    public ProductsV1Tests(ApiTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Services.GetRequiredService<PurpleAlienCorpClient>();
    }

    [Fact]
    public async Task GetProduct_WhenValidInput_ReturnsProduct()
    {
        var products = await _client.ProductsGET2Async();
        var product = products.Items.First();

        var response = await _client.ProductsGETAsync(product.Id);

        response.Should().NotBeNull();
        response.Product.Should().NotBeNull();
        response.Product.Should().BeEquivalentTo(product);
    }
    
    [Fact]
    public async Task GetProduct_WhenInvalidInput_Returns404()
    {
        var ex = await Assert.ThrowsAsync<ApiException<ProblemDetails>>(() =>
            _client.ProductsGETAsync(Guid.NewGuid()));

        ex.StatusCode.Should().Be(404);
    }
    
    [Fact]
    public async Task GetProducts_WhenValidInput_ReturnsProducts()
    {
        var products = await _client.ProductsGET2Async();

        products.Should().NotBeNull();
        products.Items.Should().NotBeNullOrEmpty();
    }
    
    [Fact]
    public async Task UpdateProduct_WhenValidInput_ReturnsSuccess()
    {
        var products = await _client.ProductsGET2Async();
        var product = products.Items.First();
        
        await _client.ProductsPUTAsync(product.Id, new UpdateProductRequest
        {
            Description = "Test description"
        });

        var updatedProduct = await _client.ProductsGETAsync(product.Id);
        
        updatedProduct.Should().NotBeNull();
        updatedProduct.Product.Should().NotBeNull();
        updatedProduct.Product.Description.Should().Be("Test description");
    }
    
    [Fact]
    public async Task UpdateProduct_WhenInvalidId_Returns404()
    {
        var ex = await Assert.ThrowsAsync<ApiException>(() =>
            _client.ProductsPUTAsync(Guid.NewGuid(), new UpdateProductRequest
            {
                Description = "Test description"
            }));

        ex.StatusCode.Should().Be(404);
    }
    
    [Fact]
    public async Task UpdateProduct_WhenInvalidDescription_Returns400()
    {
        var products = await _client.ProductsGET2Async();
        var product = products.Items.First();
        
        var ex = await Assert.ThrowsAsync<ApiException>(() =>
            _client.ProductsPUTAsync(product.Id, new UpdateProductRequest
            {
                Description = null
            }));

        ex.StatusCode.Should().Be(400);
    }
}