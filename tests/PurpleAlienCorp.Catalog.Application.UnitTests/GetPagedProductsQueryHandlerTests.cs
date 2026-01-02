using FluentAssertions;
using Moq;
using PurpleAlienCorp.Catalog.Application.Queries.GetPagedProducts;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Application.UnitTests;

[Collection("api")]
public class GetPagedProductsQueryHandlerTests
{
    readonly Mock<IProductReadService> _productReadService = new();
    
    [Fact]
    public async Task Handle_WhenCalled_ReturnsPageFromReadService()
    {
        var pagination = new PaginationQuery(2, 10);

        var expected = new Page<ProductDto>(
            new List<ProductDto> { new() { Id = Guid.NewGuid() } },
            new PageMetadata(2, 10, 123));
        
        _productReadService.Setup(x => x.GetPaged(pagination, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var handler = new GetPagedProductsQueryHandler(_productReadService.Object);

        var result = await handler.Handle(new GetPagedProductsQuery(pagination), CancellationToken.None);

        result.Metadata.Page.Should().Be(2);
        result.Metadata.PageSize.Should().Be(10);
        result.Metadata.Total.Should().Be(123);
        result.Items.Should().NotBeEmpty();
        result.Items.Should().ContainSingle();
    }
}