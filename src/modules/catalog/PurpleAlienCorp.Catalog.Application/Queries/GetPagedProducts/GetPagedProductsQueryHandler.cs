using MediatR;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetPagedProducts;

public sealed class GetPagedProductsQueryHandler : IRequestHandler<GetPagedProductsQuery, Page<ProductDto>>
{
    private readonly IProductReadService _productReadService;

    public GetPagedProductsQueryHandler(
        IProductReadService productReadService)
    {
        _productReadService = productReadService;
    }
    
    public async Task<Page<ProductDto>> Handle(GetPagedProductsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var page = await _productReadService.GetPaged(request.Pagination, cancellationToken);

        return new Page<ProductDto>(
            page.Items,
            page.Metadata);
    }
}