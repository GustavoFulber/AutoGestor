using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Lgpd
{
    public record GetAceiteTermoQuery(int UsuarioId) : IRequest<AceiteTermo?>;
}
