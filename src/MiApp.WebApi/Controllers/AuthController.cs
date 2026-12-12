using MediatR;
using Microsoft.AspNetCore.Mvc;
using MiApp.Application.Features.Auth.Commands.Login;

namespace MiApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Validates the credentials and returns a JWT. Bad credentials -> 401.
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginCommand command)
    {
        var resultado = await _mediator.Send(command);
        return Ok(resultado);
    }
}
