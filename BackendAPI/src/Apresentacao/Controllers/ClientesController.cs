using Aplicacao.Commands.Clientes;
using Aplicacao.Queries.Clientes;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClientesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAll([FromQuery] bool apenasAtivos = false)
        {
            var result = await _mediator.Send(new GetAllClientesQuery { ApenasAtivos = apenasAtivos });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var result = await _mediator.Send(new GetClienteByIdQuery { Id = id });
            
            if (result == null)
                return NotFound();
                
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Create([FromBody] CreateClienteCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Cliente>> Update(int id, [FromBody] UpdateClienteCommand command)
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

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteClienteCommand { Id = id });
            
            if (!result)
                return NotFound();
                
            return NoContent();
        }
    }
}
