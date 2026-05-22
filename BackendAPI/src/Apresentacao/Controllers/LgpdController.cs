using Aplicacao.Commands.Lgpd;
using Aplicacao.Queries.Lgpd;
using Aplicacao.Settings;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Apresentacao.Controllers
{
    [ApiController]
    [Route("api/lgpd")]
    [Authorize]
    public class LgpdController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LgpdController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("aceite-termos")]
        public async Task<IActionResult> RegistrarAceite([FromBody] RegistrarAceiteRequest request)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == 0) return Unauthorized();

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
            var userAgent = Request.Headers.UserAgent.ToString();

            var id = await _mediator.Send(new RegistrarAceiteTermoCommand(
                usuarioId,
                request.VersaoPoliticaPrivacidade,
                request.VersaoTermosUso,
                ip,
                userAgent
            ));

            return Ok(new { id });
        }

        [HttpGet("aceite-termos/meu")]
        public async Task<IActionResult> ObterMeuAceite()
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == 0) return Unauthorized();

            var aceite = await _mediator.Send(new GetAceiteTermoQuery(usuarioId));

            return Ok(new
            {
                aceitou = aceite != null,
                versaoPoliticaPrivacidadeAtual = LgpdVersoes.PoliticaPrivacidade,
                versaoTermosUsoAtual = LgpdVersoes.TermosUso,
                versaoPoliticaPrivacidadeAceita = aceite?.VersaoPoliticaPrivacidade,
                versaoTermosUsoAceita = aceite?.VersaoTermosUso,
                dataAceite = aceite?.DataAceite,
                precisaReaceitar = aceite == null
                    || aceite.VersaoPoliticaPrivacidade != LgpdVersoes.PoliticaPrivacidade
                    || aceite.VersaoTermosUso != LgpdVersoes.TermosUso
            });
        }

        [HttpGet("versoes")]
        [AllowAnonymous]
        public IActionResult ObterVersoes()
        {
            return Ok(new
            {
                versaoPoliticaPrivacidade = LgpdVersoes.PoliticaPrivacidade,
                versaoTermosUso = LgpdVersoes.TermosUso
            });
        }

        [HttpPost("solicitacoes")]
        public async Task<IActionResult> CriarSolicitacao([FromBody] CriarSolicitacaoRequest request)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == 0) return Unauthorized();

            var id = await _mediator.Send(new CriarSolicitacaoLgpdCommand(
                usuarioId,
                request.TipoSolicitacao,
                request.Descricao
            ));

            return CreatedAtAction(nameof(ListarMinhasSolicitacoes), new { id }, new { id });
        }

        [HttpGet("solicitacoes/minhas")]
        public async Task<IActionResult> ListarMinhasSolicitacoes()
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == 0) return Unauthorized();

            var solicitacoes = await _mediator.Send(new GetSolicitacoesLgpdQuery(usuarioId));
            return Ok(solicitacoes.Select(MapearSolicitacao));
        }

        [HttpGet("solicitacoes")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ListarTodasSolicitacoes()
        {
            var solicitacoes = await _mediator.Send(new GetSolicitacoesLgpdQuery(null));
            return Ok(solicitacoes.Select(MapearSolicitacao));
        }

        [HttpPut("solicitacoes/{id}/responder")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ResponderSolicitacao(int id, [FromBody] ResponderSolicitacaoRequest request)
        {
            var sucesso = await _mediator.Send(new ResponderSolicitacaoLgpdCommand(id, request.NovoStatus, request.Resposta));
            if (!sucesso) return NotFound();
            return NoContent();
        }

        [HttpGet("exportar-dados")]
        public async Task<IActionResult> ExportarDados()
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == 0) return Unauthorized();

            var nome = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            var perfil = User.FindFirst("Perfil")?.Value ?? "";

            var aceite = await _mediator.Send(new GetAceiteTermoQuery(usuarioId));
            var solicitacoes = await _mediator.Send(new GetSolicitacoesLgpdQuery(usuarioId));

            var dados = new
            {
                usuarioId,
                nome,
                email,
                perfil,
                aceiteTermos = aceite == null ? null : new
                {
                    versaoPoliticaPrivacidade = aceite.VersaoPoliticaPrivacidade,
                    versaoTermosUso = aceite.VersaoTermosUso,
                    dataAceite = aceite.DataAceite
                },
                solicitacoesLgpd = solicitacoes.Select(s => new
                {
                    s.Id,
                    tipo = s.TipoSolicitacao.ToString(),
                    s.Descricao,
                    status = s.Status.ToString(),
                    s.CriadoEm,
                    s.ConcluidoEm
                }),
                exportadoEm = DateTime.UtcNow
            };

            return Ok(dados);
        }

        [HttpPost("anonimizar-usuario/{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> AnonimizarUsuario(int id)
        {
            var sucesso = await _mediator.Send(new AnonimizarUsuarioCommand(id));
            if (!sucesso) return NotFound(new { mensagem = "Usuário não encontrado ou já anonimizado." });
            return Ok(new { mensagem = "Usuário anonimizado com sucesso." });
        }

        [HttpPost("anonimizar-cliente/{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> AnonimizarCliente(int id)
        {
            var sucesso = await _mediator.Send(new AnonimizarClienteCommand(id));
            if (!sucesso) return NotFound(new { mensagem = "Cliente não encontrado ou já anonimizado." });
            return Ok(new { mensagem = "Cliente anonimizado com sucesso." });
        }

        private int ObterUsuarioId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out int id) ? id : 0;
        }

        private static object MapearSolicitacao(SolicitacaoLgpd s) => new
        {
            s.Id,
            s.UsuarioId,
            nomeUsuario = s.Usuario?.Nome,
            tipoSolicitacao = s.TipoSolicitacao.ToString(),
            tipoSolicitacaoValor = (int)s.TipoSolicitacao,
            s.Descricao,
            status = s.Status.ToString(),
            statusValor = (int)s.Status,
            s.Resposta,
            s.CriadoEm,
            s.AtualizadoEm,
            s.ConcluidoEm
        };
    }

    public record RegistrarAceiteRequest(string VersaoPoliticaPrivacidade, string VersaoTermosUso);

    public record CriarSolicitacaoRequest(TipoSolicitacaoLgpd TipoSolicitacao, string Descricao);

    public record ResponderSolicitacaoRequest(StatusSolicitacaoLgpd NovoStatus, string Resposta);
}
