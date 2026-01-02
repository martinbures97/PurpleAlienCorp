using MediatR;
using PurpleAlienCorp.Catalog.Application.Abstractions;

namespace PurpleAlienCorp.Catalog.Application.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly ICatalogUnitOfWork _catalogUnitOfWork;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ICatalogUnitOfWork catalogUnitOfWork)
    {
        _productRepository = productRepository;
        _catalogUnitOfWork = catalogUnitOfWork;
    }
    
    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var product = await _productRepository.GetProduct(request.ProductId, cancellationToken);

        product.SetDescription(request.Description);
        
        _productRepository.UpdateProduct(product);

        await _catalogUnitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}