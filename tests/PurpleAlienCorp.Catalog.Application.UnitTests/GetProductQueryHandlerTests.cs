using FluentAssertions;
using Moq;
using PurpleAlienCorp.Catalog.Application.Queries.GetProduct;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Domain;

namespace PurpleAlienCorp.Catalog.Application.UnitTests;

[Collection("api")]
public class GetProductQueryHandlerTests
{
    readonly Mock<IProductReadService> _productReadService = new();
    
    [Fact]
    public async Task GetProduct_ValidId_ReturnsProduct()
    {
        var product = new ProductDto
        {
            Id = Guid.NewGuid()
        };
        
        var handler = new GetProductQueryHandler(_productReadService.Object);
        _productReadService.Setup(x => x.GetById(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        
        var result = await handler.Handle(new GetProductQuery(product.Id), CancellationToken.None);

        Assert.Equal(product.Id, result.Id);
        _productReadService.Verify(x => x.GetById(product.Id, It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Fact]
    public async Task GetProduct_InvalidId_ThrowsEntityNotFoundException()
    {
        var productId = Guid.NewGuid();
        
        var handler = new GetProductQueryHandler(_productReadService.Object);
        
        var ex = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            handler.Handle(new GetProductQuery(productId), CancellationToken.None));

        ex.Should().NotBeNull();
        ex.Should().BeOfType<EntityNotFoundException>();
        
        _productReadService.Verify(x => x.GetById(productId, It.IsAny<CancellationToken>()), Times.Once);
    }
}