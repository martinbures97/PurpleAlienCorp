using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace PurpleAlienCorp.Api.Controllers;

[ApiController]
public abstract class ApiController : Controller
{
    protected IMediator Mediator { get; }
    protected IMapper Mapper { get; }

    protected ApiController(
        IMediator mediator,
        IMapper mapper)
    {
        Mediator = mediator;
        Mapper = mapper;
    }
}