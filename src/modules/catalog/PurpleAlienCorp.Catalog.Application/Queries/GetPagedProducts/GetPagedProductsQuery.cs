using MediatR;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetPagedProducts;

public record GetPagedProductsQuery(PaginationQuery Pagination) : IRequest<Page<ProductDto>>;