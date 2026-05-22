using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public record RegistrarAceiteTermoCommand(
        int UsuarioId,
        string VersaoPoliticaPrivacidade,
        string VersaoTermosUso,
        string Ip,
        string UserAgent
    ) : IRequest<int>;
}
