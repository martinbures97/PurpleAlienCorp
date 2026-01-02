using MediatR;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, CollectionResult<ProductDto>>
{
    private readonly IProductReadService _productReadService;

    public GetProductsQueryHandler(
        IProductReadService productReadService)
    {
        _productReadService = productReadService;
    }
    
    public async Task<CollectionResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var products = await _productReadService.GetAll(cancellationToken);
        
        return new CollectionResult<ProductDto>(products);
    }
}