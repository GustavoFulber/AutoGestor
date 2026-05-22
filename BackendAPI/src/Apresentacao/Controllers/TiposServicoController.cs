using Aplicacao.Commands.TiposServico;
using Aplicacao.Queries.TiposServico;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers;

[ApiController]
[Route("api/tipos-servico")]
[Authorize]
public class TiposServicoController : ControllerBase
{
    private readonly IMediator _mediator;

    public TiposServicoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string busca = "")
    {
        var resultado = await _mediator.Send(new GetAllTiposServicoQuery { Busca = busca });
        return Ok(resultado);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string busca = "", [FromQuery] int limite = 10)
    {
        var resultado = await _mediator.Send(new SearchTiposServicoQuery { Busca = busca, Limite = limite });
        return Ok(resultado);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var resultado = await _mediator.Send(new GetTipoServicoByIdQuery { Id = id });
        if (resultado == null) return NotFound();
        return Ok(resultado);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create([FromBody] CreateTipoServicoCommand command)
    {
        var resultado = await _mediator.Send(command);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTipoServicoCommand command)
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
        var resultado = await _mediator.Send(new DeleteTipoServicoCommand { Id = id });
        if (!resultado) return NotFound();
        return NoContent();
    }
}
