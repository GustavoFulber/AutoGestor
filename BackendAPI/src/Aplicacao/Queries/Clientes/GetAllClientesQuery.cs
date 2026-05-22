using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Clientes
{
    public record GetAllClientesQuery : IRequest<IEnumerable<Cliente>>
    {
        public bool ApenasAtivos { get; init; } = false;
    }
}
