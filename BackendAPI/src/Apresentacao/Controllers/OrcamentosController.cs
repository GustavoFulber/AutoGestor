using Aplicacao.Commands.Orcamentos;
using Aplicacao.Queries.Orcamentos;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrcamentosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrcamentosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Orcamento>>> GetAll(
            [FromQuery] int? clienteId,
            [FromQuery] StatusOrcamento? status,
            [FromQuery] bool incluirArquivados = false)
        {
            var result = await _mediator.Send(new GetAllOrcamentosQuery
            {
                ClienteId = clienteId,
                Status = status,
                IncluirArquivados = incluirArquivados
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Orcamento>> GetById(int id)
        {
            var result = await _mediator.Send(new GetOrcamentoByIdQuery { Id = id });
            if (result == null)
                return NotFound(new { message = "Orçamento não encontrado." });
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Orcamento>> Create([FromBody] CreateOrcamentoCommand command)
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
        public async Task<ActionResult<Orcamento>> Update(int id, [FromBody] UpdateOrcamentoCommand command)
        {
            command.Id = id;
            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/itens-servico")]
        public async Task<ActionResult<ItemServicoOrcamento>> AddItemServico(int id, [FromBody] AddItemServicoOrcamentoCommand command)
        {
            command.OrcamentoId = id;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}/itens-servico/{itemId}")]
        public async Task<ActionResult<ItemServicoOrcamento>> UpdateItemServico(int id, int itemId, [FromBody] UpdateItemServicoOrcamentoCommand command)
        {
            command.OrcamentoId = id;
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
                await _mediator.Send(new RemoveItemServicoOrcamentoCommand { OrcamentoId = id, ItemId = itemId });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/itens-peca")]
        public async Task<ActionResult<ItemPecaOrcamento>> AddItemPeca(int id, [FromBody] AddItemPecaOrcamentoCommand command)
        {
            command.OrcamentoId = id;
            try { return Ok(await _mediator.Send(command)); }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id}/itens-peca/{itemId}")]
        public async Task<ActionResult<ItemPecaOrcamento>> UpdateItemPeca(int id, int itemId, [FromBody] UpdateItemPecaOrcamentoCommand command)
        {
            command.OrcamentoId = id;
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
                await _mediator.Send(new RemoveItemPecaOrcamentoCommand { OrcamentoId = id, ItemId = itemId });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/aprovar")]
        public async Task<ActionResult<Orcamento>> Aprovar(int id)
        {
            try
            {
                var result = await _mediator.Send(new AprovarOrcamentoCommand { Id = id });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/cancelar")]
        public async Task<ActionResult<Orcamento>> Cancelar(int id)
        {
            try
            {
                var result = await _mediator.Send(new CancelarOrcamentoCommand { Id = id });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/arquivar")]
        public async Task<ActionResult<Orcamento>> Arquivar(int id)
        {
            try
            {
                var result = await _mediator.Send(new ArquivarOrcamentoCommand { Id = id });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/desarquivar")]
        public async Task<ActionResult<Orcamento>> Desarquivar(int id)
        {
            try
            {
                var result = await _mediator.Send(new DesarquivarOrcamentoCommand { Id = id });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("{id}/converter-ordem-servico")]
        public async Task<ActionResult<Servico>> ConverterEmOS(int id, [FromBody] ConverterOrcamentoEmOSRequest? request)
        {
            try
            {
                var result = await _mediator.Send(new ConverterOrcamentoEmOSCommand
                {
                    OrcamentoId = id,
                    ClienteId = request?.ClienteId,
                    VeiculoId = request?.VeiculoId,
                    NomeCliente = request?.NomeCliente,
                    CpfCnpjCliente = request?.CpfCnpjCliente,
                    TelefoneCliente = request?.TelefoneCliente,
                    Placa = request?.Placa,
                    MarcaVeiculo = request?.MarcaVeiculo,
                    ModeloVeiculo = request?.ModeloVeiculo,
                    AnoVeiculo = request?.AnoVeiculo
                });
                return Ok(result);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.StartsWith("CONVERTED:"))
                {
                    var osId = ex.Message.Replace("CONVERTED:", "");
                    return BadRequest(new { message = "Orçamento já convertido em OS.", ordemServicoId = int.Parse(osId), jaConvertido = true });
                }
                if (ex.Message == "MISSING_CLIENTE")
                    return BadRequest(new { message = "Para gerar a Ordem de Serviço, informe o cliente deste orçamento.", codigo = "MISSING_CLIENTE" });
                if (ex.Message == "MISSING_VEICULO")
                    return BadRequest(new { message = "Para gerar a Ordem de Serviço, informe o veículo ou a placa.", codigo = "MISSING_VEICULO" });
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Atendente")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var orcamento = await _mediator.Send(new GetOrcamentoByIdQuery { Id = id });
                if (orcamento == null)
                    return NotFound(new { message = "Orçamento não encontrado." });
                if (orcamento.Status == StatusOrcamento.ConvertidoEmOS)
                    return BadRequest(new { message = "Não é possível excluir um orçamento convertido em OS." });
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        }
    }

    public class ConverterOrcamentoEmOSRequest
    {
        public int? ClienteId { get; set; }
        public int? VeiculoId { get; set; }
        public string? NomeCliente { get; set; }
        public string? CpfCnpjCliente { get; set; }
        public string? TelefoneCliente { get; set; }
        public string? Placa { get; set; }
        public string? MarcaVeiculo { get; set; }
        public string? ModeloVeiculo { get; set; }
        public int? AnoVeiculo { get; set; }
    }
}
