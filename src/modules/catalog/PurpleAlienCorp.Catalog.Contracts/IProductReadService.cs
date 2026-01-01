using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Contracts;

public interface IProductReadService
{
    Task<ProductDto?> GetById(Guid id, CancellationToken cancellationToken);
    
    Task<IReadOnlyList<ProductDto>> GetAll(CancellationToken cancellationToken);
    
    Task<Page<ProductDto>> GetPaged(PaginationQuery paginationQuery, CancellationToken cancellationToken);
}