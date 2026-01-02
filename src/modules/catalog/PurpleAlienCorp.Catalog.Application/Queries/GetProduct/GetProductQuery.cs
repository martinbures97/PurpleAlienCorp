using MediatR;
using PurpleAlienCorp.Catalog.Contracts;

namespace PurpleAlienCorp.Catalog.Application.Queries.GetProduct;

public record GetProductQuery(Guid ProductId) : IRequest<ProductDto>;