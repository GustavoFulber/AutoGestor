using Aplicacao.Commands.Veiculos;
using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VeiculosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VeiculosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetAll([FromQuery] bool apenasAtivos = false)
        {
            var result = await _mediator.Send(new GetAllVeiculosQuery { ApenasAtivos = apenasAtivos });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Veiculo>> GetById(int id)
        {
            var result = await _mediator.Send(new GetVeiculoByIdQuery { Id = id });
            
            if (result == null)
                return NotFound();
                
            return Ok(result);
        }

        [HttpGet("placa/{placa}")]
        public async Task<ActionResult<Veiculo>> GetByPlaca(string placa)
        {
            var result = await _mediator.Send(new GetVeiculoByPlacaQuery { Placa = placa });
            
            if (result == null)
                return NotFound();
                
            return Ok(result);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetByCliente(int clienteId)
        {
            var result = await _mediator.Send(new GetVeiculosByClienteQuery { ClienteId = clienteId });
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Veiculo>> Create([FromBody] CreateVeiculoCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex) when (ex.Message.StartsWith("DUPLICADO:"))
            {
                var partes = ex.Message.Split(':', 3);
                var veiculoId = int.Parse(partes[1]);
                return Conflict(new { message = "Este veículo já está cadastrado para este cliente.", veiculoExistenteId = veiculoId, duplicado = true });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Veiculo>> Update(int id, [FromBody] UpdateVeiculoCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID da URL não coincide com o ID do corpo da requisição");

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/quilometragem")]
        public async Task<ActionResult<Veiculo>> AtualizarQuilometragem(int id, [FromBody] AtualizarQuilometragemRequest request)
        {
            try
            {
                var veiculo = await _mediator.Send(new GetVeiculoByIdQuery { Id = id });
                if (veiculo == null) return NotFound();

                if (request.Quilometragem < veiculo.QuilometragemAtual && !request.ForcarAtualizacao)
                    return BadRequest(new
                    {
                        message = $"O KM informado ({request.Quilometragem:N0} km) é menor que o KM atual cadastrado ({veiculo.QuilometragemAtual:N0} km). Confirme para atualizar mesmo assim.",
                        kmAtual = veiculo.QuilometragemAtual,
                        kmNovo = request.Quilometragem,
                        exigeConfirmacao = true
                    });

                var command = new UpdateVeiculoCommand
                {
                    Id = id,
                    ClienteId = veiculo.ClienteId,
                    Placa = veiculo.Placa,
                    Marca = veiculo.Marca,
                    Modelo = veiculo.Modelo,
                    Ano = veiculo.Ano,
                    Cor = veiculo.Cor,
                    QuilometragemAtual = request.Quilometragem,
                    Observacoes = veiculo.Observacoes,
                    Ativo = veiculo.Ativo
                };

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _mediator.Send(new DeleteVeiculoCommand { Id = id });

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                return BadRequest(new { message = "Este veículo não pode ser excluído pois possui histórico de serviços, agendamentos ou manutenções. Desative-o em vez de excluir." });
            }
        }
    }

    public class AtualizarQuilometragemRequest
    {
        public int Quilometragem { get; set; }
        public bool ForcarAtualizacao { get; set; } = false;
    }
}
