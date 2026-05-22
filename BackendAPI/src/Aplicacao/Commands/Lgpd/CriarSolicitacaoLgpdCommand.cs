using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public record CriarSolicitacaoLgpdCommand(
        int UsuarioId,
        TipoSolicitacaoLgpd TipoSolicitacao,
        string Descricao
    ) : IRequest<int>;
}
