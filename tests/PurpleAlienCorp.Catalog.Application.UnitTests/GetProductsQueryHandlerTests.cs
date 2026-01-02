using FluentAssertions;
using Moq;
using PurpleAlienCorp.Catalog.Application.Queries.GetProducts;
using PurpleAlienCorp.Catalog.Contracts;

namespace PurpleAlienCorp.Catalog.Application.UnitTests;

[Collection("api")]
public class GetProductsQueryHandlerTests
{
    readonly Mock<IProductReadService> _productReadService = new();
    
    [Fact]
    public async Task GetProducts_ReturnsProducts()
    {
        var product = new ProductDto
        {
            Id = Guid.NewGuid()
        };
        
        var handler = new GetProductsQueryHandler(_productReadService.Object);
        _productReadService.Setup(x => x.GetAll(It.IsAny<CancellationToken>())).ReturnsAsync(new List<ProductDto> { product });
        
        var result = await handler.Handle(new GetProductsQuery(), CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().NotBeNullOrEmpty();
        result.Items.Should().BeEquivalentTo(new List<ProductDto> { product });
        _productReadService.Verify(x => x.GetAll(It.IsAny<CancellationToken>()), Times.Once);
    }
}