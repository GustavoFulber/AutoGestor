using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Servicos
{
    public record GetServicoByIdQuery : IRequest<Servico?>
    {
        public int Id { get; init; }
    }
}
