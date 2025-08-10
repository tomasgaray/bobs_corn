using BobCorn.Handles.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace BobCorn.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IMediator _mediator;
    public ItemController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try
        {
            var request = new GetItemsCommand();
            var items = await _mediator.Send(request, cancellationToken);
            return Ok(items);
        }
        catch (Exception ex)
        {
            //TODO move this to middleware
            Console.Write(ex.Message);
            return StatusCode(500);
        }
    }
}
