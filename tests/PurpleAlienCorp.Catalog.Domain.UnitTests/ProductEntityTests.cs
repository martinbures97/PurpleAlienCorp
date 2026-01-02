using FluentAssertions;

namespace PurpleAlienCorp.Catalog.Domain.UnitTests;

[Collection("api")]
public class ProductEntityTests
{
    [Fact]
    public void SetDescription_WhenValidInput_ShouldSetDescription()
    {
        var product = new ProductEntity();
        
        product.SetDescription("Test");
        
        product.Description.Should().Be("Test");
    }
    
    [Fact]
    public void SetDescription_WhenInvalidInput_ShouldThrowDomainException()
    {
        var product = new ProductEntity();

        var ex = Assert.Throws<ProductDescriptionCannotBeEmptyException>(() => product.SetDescription(string.Empty));

        ex.Should().NotBeNull();
        ex.Should().BeOfType<ProductDescriptionCannotBeEmptyException>();
    }
}