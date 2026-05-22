using Aplicacao.Commands.Pix;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PixController : ControllerBase
{
    private readonly IMediator _mediator;

    public PixController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("gerar")]
    public async Task<ActionResult<GerarPixResponse>> Gerar([FromBody] GerarPixCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
