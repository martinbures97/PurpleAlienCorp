using PurpleAlienCorp.Catalog.Domain;

namespace PurpleAlienCorp.Catalog.Application.Abstractions;

public interface ICatalogQueryService
{
    IQueryable<ProductEntity> Products { get; }
}