using MediatR;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Catalog.Domain;
using PurpleAlienCorp.Shared.Domain;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetProduct;

public sealed class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto>
{
    private readonly IProductReadService _productReadService;

    public GetProductQueryHandler(IProductReadService productReadService)
    {
        _productReadService = productReadService;
    }
    
    public async Task<ProductDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var productDto = await _productReadService.GetById(request.ProductId, cancellationToken);

        if (productDto is null)
        {
            throw new EntityNotFoundException(nameof(ProductEntity), request.ProductId);    
        }
        
        return productDto;
    }
}