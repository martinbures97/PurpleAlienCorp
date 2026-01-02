using Asp.Versioning;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PurpleAlienCorp.Api.Requests;
using PurpleAlienCorp.Api.Responses.V2;
using PurpleAlienCorp.Catalog.Application.Queries.GetPagedProducts;
using PurpleAlienCorp.Shared.Application.Pagination;

namespace PurpleAlienCorp.Api.Controllers.V2;

/// <summary>Products API V2.</summary>
[ApiVersion(ApiVersions.V2)]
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

    /// <summary>Gets paged products.</summary>
    /// <param name="request">Pagination request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product was found.</response>
    [HttpGet]
    [ProducesResponseType<GetProductsResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProduct([FromQuery] PaginationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        var paginationQuery = Mapper.Map<PaginationQuery>(request);
        var query = new GetPagedProductsQuery(paginationQuery);
        
        var page = await Mediator.Send(query, cancellationToken);
        var response = Mapper.Map<GetProductsResponse>(page);
        
        return Ok(response);
    }
}