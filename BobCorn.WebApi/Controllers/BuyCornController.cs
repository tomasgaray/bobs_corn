using BobCorn.Handles.Commands;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobCorn.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuyCornController : ControllerBase
{
    private readonly IMediator _mediator;
    public BuyCornController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> SignUp([FromBody] BuyCornCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var client = await _mediator.Send(request, cancellationToken);
            return Ok(client);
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
