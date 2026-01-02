using Asp.Versioning;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PurpleAlienCorp.Api.Requests.V1;
using PurpleAlienCorp.Api.Responses.V1;
using PurpleAlienCorp.Catalog.Application.Commands.UpdateProduct;
using PurpleAlienCorp.Catalog.Application.Queries.GetProduct;
using PurpleAlienCorp.Catalog.Application.Queries.GetProducts;

namespace PurpleAlienCorp.Api.Controllers.V1;

/// <summary>Products API V1.</summary>
[ApiVersion(ApiVersions.V1)]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController : ApiController
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        ILogger<ProductsController> logger,
        IMediator mediator,
        IMapper mapper) : base(mediator, mapper)
    {
        _logger = logger;
    }

    /// <summary>Gets product by id.</summary>
    /// <param name="productId">Product identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product was found.</response>
    /// <response code="404">Product was not found.</response>
    [HttpGet("{productId:guid}")]
    [ProducesResponseType<GetProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(
        [FromRoute] Guid productId,
        CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(productId);
        var product = await Mediator.Send(query, cancellationToken);
        var response = Mapper.Map<GetProductResponse>(product);
        
        return Ok(response);
    }
    
    /// <summary>Gets all products.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product was found.</response>
    [HttpGet]
    [ProducesResponseType<GetProductsResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts(CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery();
        var result = await Mediator.Send(query, cancellationToken);
        var response = Mapper.Map<GetProductsResponse>(result);
        
        return Ok(response);
    }

    /// <summary>Updates product.</summary>
    /// <param name="productId">Product ID.</param>
    /// <param name="request">Request body.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Product updated.</response>
    /// <response code="404">Product was not found.</response>
    /// <response code="400">Bad request.</response>
    [HttpPut("{productId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProduct(
        [FromRoute] Guid productId,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var command = new UpdateProductCommand(productId, request.Description);
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }
}