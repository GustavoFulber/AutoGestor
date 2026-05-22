using Aplicacao.Commands.Empresa;
using Aplicacao.Queries.Empresa;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apresentacao.Controllers;

[ApiController]
[Route("api/empresa")]
public class EmpresaController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmpresaController(IMediator mediator) => _mediator = mediator;

    [HttpGet("configuracao")]
    [AllowAnonymous]
    public async Task<ActionResult<EmpresaConfiguracao>> GetConfiguracao()
    {
        var result = await _mediator.Send(new GetEmpresaConfiguracaoQuery());
        if (result == null)
            return Ok(new EmpresaConfiguracao
            {
                NomeEmpresa = "AutoGestor Oficinas",
                NomeCurto = "AutoGestor",
                CorPrimaria = "#0f766e",
                CorSecundaria = "#000000",
                CorTexto = "#ffffff"
            });
        return Ok(result);
    }

    [HttpPut("configuracao")]
    [Authorize]
    public async Task<ActionResult<EmpresaConfiguracao>> SaveConfiguracao([FromBody] SaveEmpresaConfiguracaoCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
