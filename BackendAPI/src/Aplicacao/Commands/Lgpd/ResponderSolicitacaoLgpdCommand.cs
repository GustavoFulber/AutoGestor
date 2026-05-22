using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public record ResponderSolicitacaoLgpdCommand(
        int SolicitacaoId,
        StatusSolicitacaoLgpd NovoStatus,
        string Resposta
    ) : IRequest<bool>;
}
