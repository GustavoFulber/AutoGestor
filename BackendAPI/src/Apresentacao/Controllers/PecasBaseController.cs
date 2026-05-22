using Aplicacao.Commands.PecasBase;
using Aplicacao.Queries.PecasBase;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers;

[ApiController]
[Route("api/pecas-base")]
[Authorize]
public class PecasBaseController : ControllerBase
{
    private readonly IMediator _mediator;

    public PecasBaseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string busca = "")
    {
        var resultado = await _mediator.Send(new GetAllPecasBaseQuery { Busca = busca });
        return Ok(resultado);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string busca = "", [FromQuery] int limite = 10)
    {
        var resultado = await _mediator.Send(new SearchPecasBaseQuery { Busca = busca, Limite = limite });
        return Ok(resultado);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var resultado = await _mediator.Send(new GetPecaBaseByIdQuery { Id = id });
        if (resultado == null) return NotFound();
        return Ok(resultado);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create([FromBody] CreatePecaBaseCommand command)
    {
        var resultado = await _mediator.Send(command);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePecaBaseCommand command)
    {
        command.Id = id;
        try
        {
            var resultado = await _mediator.Send(command);
            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await _mediator.Send(new DeletePecaBaseCommand { Id = id });
        if (!resultado) return NotFound();
        return NoContent();
    }
}
