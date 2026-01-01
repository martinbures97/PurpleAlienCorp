using Microsoft.EntityFrameworkCore;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Domain;
using PurpleAlienCorp.Shared.Domain;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database.Repositories;

internal class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _dbContext;

    public ProductRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<ProductEntity> GetProduct(Guid id, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            throw new EntityNotFoundException(nameof(ProductEntity), id);
        }

        return product;
    }

    public void AddProduct(ProductEntity product)
    {
        _dbContext.Products.Add(product);
    }

    public void UpdateProduct(ProductEntity product)
    {
        _dbContext.Products.Update(product);
    }
}