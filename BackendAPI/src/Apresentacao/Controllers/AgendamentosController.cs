using Aplicacao.Commands.Agendamentos;
using Aplicacao.Queries.Agendamentos;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly IMediator _mediator;

    public AgendamentosController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Agendamento>>> GetAll(
        [FromQuery] StatusAgendamento? status,
        [FromQuery] DateTime? data,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] string? clienteNome,
        [FromQuery] string? placa,
        [FromQuery] string? tipoServico)
    {
        var result = await _mediator.Send(new GetAllAgendamentosQuery
        {
            Status = status,
            Data = data,
            DataInicio = dataInicio,
            DataFim = dataFim,
            ClienteNome = clienteNome,
            Placa = placa,
            TipoServico = tipoServico
        });
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Agendamento>> GetById(int id)
    {
        var result = await _mediator.Send(new GetAgendamentoByIdQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Agendamento>> Create([FromBody] CreateAgendamentoCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Agendamento>> Editar(int id, [FromBody] EditarAgendamentoCommand command)
    {
        command.Id = id;
        try { return Ok(await _mediator.Send(command)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("{id}/aprovar")]
    public async Task<ActionResult<Agendamento>> Aprovar(int id)
    {
        try { return Ok(await _mediator.Send(new AprovarAgendamentoCommand { Id = id })); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("{id}/cancelar")]
    public async Task<ActionResult<Agendamento>> Cancelar(int id, [FromBody] CancelarAgendamentoRequest? request)
    {
        try
        {
            return Ok(await _mediator.Send(new CancelarAgendamentoCommand
            {
                Id = id,
                Motivo = request?.Motivo ?? string.Empty
            }));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("{id}/reagendar")]
    public async Task<ActionResult<Agendamento>> Reagendar(int id, [FromBody] ReagendarAgendamentoCommand command)
    {
        command.Id = id;
        try { return Ok(await _mediator.Send(command)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("{id}/criar-os")]
    public async Task<ActionResult<Servico>> CriarOS(int id)
    {
        try { return Ok(await _mediator.Send(new CreateOSFromAgendamentoCommand { AgendamentoId = id })); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}

public class CancelarAgendamentoRequest
{
    public string Motivo { get; set; } = string.Empty;
}
