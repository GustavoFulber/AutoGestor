using Aplicacao.Commands.Servicos;
using Aplicacao.Queries.Servicos;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServicosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ServicosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Servico>>> GetAll(
            [FromQuery] int? clienteId,
            [FromQuery] int? veiculoId,
            [FromQuery] StatusServico? status,
            [FromQuery] DateTime? dataInicio,
            [FromQuery] DateTime? dataFim)
        {
            var result = await _mediator.Send(new GetAllServicosQuery
            {
                ClienteId = clienteId,
                VeiculoId = veiculoId,
                Status = status,
                DataInicio = dataInicio,
                DataFim = dataFim
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Servico>> GetById(int id)
        {
            var result = await _mediator.Send(new GetServicoByIdQuery { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Servico>> Create([FromBody] CreateServicoCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Servico>> Update(int id, [FromBody] UpdateServicoCommand command)
        {
            if (id != command.Id)
                return BadRequest(new { message = "ID da URL não coincide com o ID do corpo." });

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<Servico>> AtualizarStatus(int id, [FromBody] AtualizarStatusServicoRequest request)
        {
            try
            {
                var result = await _mediator.Send(new AtualizarStatusServicoCommand { Id = id, NovoStatus = request.Status });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/finalizar")]
        public async Task<ActionResult<Servico>> Finalizar(int id, [FromBody] FinalizarServicoRequest? request)
        {
            try
            {
                var result = await _mediator.Send(new FinalizarServicoCommand
                {
                    Id = id,
                    GerarMovimentacaoFinanceira = request?.GerarMovimentacaoFinanceira ?? true
                });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/registrar-pagamento")]
        public async Task<ActionResult<MovimentacaoFinanceira>> RegistrarPagamento(int id, [FromBody] RegistrarPagamentoRequest? request)
        {
            try
            {
                var result = await _mediator.Send(new RegistrarPagamentoServicoCommand
                {
                    Id = id,
                    Valor = request?.Valor,
                    Observacoes = request?.Observacoes
                });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/itens-servico")]
        public async Task<ActionResult<ItemServico>> AddItemServico(int id, [FromBody] AddItemServicoCommand command)
        {
            command.ServicoId = id;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}/itens-servico/{itemId}")]
        public async Task<ActionResult<ItemServico>> UpdateItemServico(int id, int itemId, [FromBody] UpdateItemServicoCommand command)
        {
            command.ServicoId = id;
            command.Id = itemId;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}/itens-servico/{itemId}")]
        public async Task<ActionResult> DeleteItemServico(int id, int itemId)
        {
            try
            {
                await _mediator.Send(new DeleteItemServicoCommand { ServicoId = id, Id = itemId });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/itens-peca")]
        public async Task<ActionResult<ItemPeca>> AddItemPeca(int id, [FromBody] AddItemPecaCommand command)
        {
            command.ServicoId = id;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}/itens-peca/{itemId}")]
        public async Task<ActionResult<ItemPeca>> UpdateItemPeca(int id, int itemId, [FromBody] UpdateItemPecaCommand command)
        {
            command.ServicoId = id;
            command.Id = itemId;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}/itens-peca/{itemId}")]
        public async Task<ActionResult> DeleteItemPeca(int id, int itemId)
        {
            try
            {
                await _mediator.Send(new DeleteItemPecaCommand { ServicoId = id, Id = itemId });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Atendente")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _mediator.Send(new DeleteServicoCommand { Id = id });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
            catch (DbUpdateException) { return BadRequest(new { message = "Não foi possível excluir esta Ordem de Serviço. Verifique se existem vínculos ativos que impedem a exclusão." }); }
        }
    }

    public class AtualizarStatusServicoRequest
    {
        public StatusServico Status { get; set; }
    }

    public class FinalizarServicoRequest
    {
        public bool GerarMovimentacaoFinanceira { get; set; } = true;
    }

    public class RegistrarPagamentoRequest
    {
        public decimal? Valor { get; set; }
        public string? Observacoes { get; set; }
    }
}
