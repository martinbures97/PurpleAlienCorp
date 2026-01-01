using Microsoft.EntityFrameworkCore;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

internal sealed class CatalogQueryService : ICatalogQueryService
{
    private readonly CatalogDbContext _dbContext;

    public CatalogQueryService(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IQueryable<ProductEntity> Products => _dbContext.Products.AsNoTracking();
}