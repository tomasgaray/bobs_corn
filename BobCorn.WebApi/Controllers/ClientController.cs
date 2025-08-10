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

    [HttpGet("GetByEmail")]
    public async Task<IActionResult> GetClientByEmail([FromQuery(Name = "Email")] string Email,CancellationToken cancellationToken)
    {
        try
        {
            var request = new CheckIfClientExistCommand(Email);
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
}
