using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Application.Abstractions;

public interface IProductRepository
{
    Task<ProductEntity> GetProduct(Guid id, CancellationToken cancellationToken);
    void AddProduct(ProductEntity product);
    void UpdateProduct(ProductEntity product);
}