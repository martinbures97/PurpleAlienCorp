using MediatR;

namespace PurpleAlienCorp.Catalog.Application.Commands.UpdateProduct;

public record UpdateProductCommand(Guid ProductId, string Description) : IRequest<Unit>;