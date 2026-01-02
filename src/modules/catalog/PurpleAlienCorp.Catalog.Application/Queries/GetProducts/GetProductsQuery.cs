using MediatR;
using PurpleAlienCorp.Catalog.Contracts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetProducts;

public record GetProductsQuery : IRequest<CollectionResult<ProductDto>>;