using BobCorn.Handles.Commands;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobCorn.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IMediator _mediator;
    public ClientController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("SignUp")]
    public async Task<IActionResult> SignUp([FromQuery(Name = "Email")] string Email,CancellationToken cancellationToken)
    {
        try
        {
            var request = new SignUpCommand(Email);
            var client = await _mediator.Send(request, cancellationToken);
            return Ok(client);
        }
        catch(ValidationException ex)
        {
            return BadRequest(ex.Errors);
        }
        catch (Exception ex)
        {
            //TODO move this to middleware
            Console.Write(ex.Message);
            return StatusCode(500);
        }
    }

    [HttpGet("Profile")]
    public async Task<IActionResult> GetProfile([FromQuery(Name = "Email")] string Email, CancellationToken cancellationToken)
    {
        try
        {
            var request = new GetProfileCommand(Email);
            var profile = await _mediator.Send(request, cancellationToken);
            return Ok(profile);
        }
        catch (ValidationException ex)
        {
            return BadRequest(ex.Errors);
        }
        catch (Exception ex)
        {
            //TODO move this to middleware
            Console.Write(ex.Message);
            return StatusCode(500);
        }
    }
}
