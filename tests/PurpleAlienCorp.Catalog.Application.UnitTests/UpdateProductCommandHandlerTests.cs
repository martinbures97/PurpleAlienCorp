using FluentAssertions;
using Moq;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Application.Commands.UpdateProduct;
using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Application.UnitTests;

[Collection("api")]
public class UpdateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepository = new();
    private readonly Mock<ICatalogUnitOfWork> _mockUnitOfWork = new();
    
    [Fact]
    public async Task UpdateProduct_ValidInput_IsSuccessful()
    {
        var product = new ProductEntity();
        var command = new UpdateProductCommand(product.Id, "Test");
        
        _mockRepository.Setup(x =>
            x.GetProduct(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        
        var handler = new UpdateProductCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
        
        await handler.Handle(command, CancellationToken.None);

        product.Description.Should().Be("Test");
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(x => x.GetProduct(product.Id, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(x => x.UpdateProduct(product), Times.Once);
    }
}