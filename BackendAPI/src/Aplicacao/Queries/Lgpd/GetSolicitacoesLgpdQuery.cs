using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Lgpd
{
    public record GetSolicitacoesLgpdQuery(int? UsuarioId) : IRequest<IEnumerable<SolicitacaoLgpd>>;
}
