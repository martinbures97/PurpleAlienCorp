using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PurpleAlienCorp.Catalog.Application.Abstractions;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Infrastructure.Database;

internal class ProductReadService : IProductReadService
{
    private readonly IMapper _mapper;
    private readonly ICatalogQueryService _catalogQueryService;

    public ProductReadService(IMapper mapper, ICatalogQueryService catalogQueryService)
    {
        _mapper = mapper;
        _catalogQueryService = catalogQueryService;
    }

    public async Task<ProductDto?> GetById(Guid id, CancellationToken cancellationToken)
    {
        var productDto = await _catalogQueryService.Products
            .Where(p => p.Id == id)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
        
        return productDto;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAll(CancellationToken cancellationToken)
    {
        var products = await _catalogQueryService.Products
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        
        return products;
    }
    
    public async Task<Page<ProductDto>> GetPaged(PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var query = _catalogQueryService.Products;

        var totalCount = await query.CountAsync(cancellationToken);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((paginationQuery.Page - 1) * paginationQuery.PageSize)
            .Take(paginationQuery.PageSize)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        
        return new Page<ProductDto>(
            products, 
            new PageMetadata(
                paginationQuery.Page,
                paginationQuery.PageSize,
                totalCount));
    }
}