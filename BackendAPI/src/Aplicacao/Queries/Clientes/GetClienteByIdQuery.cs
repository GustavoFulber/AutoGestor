using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Clientes
{
    public record GetClienteByIdQuery : IRequest<Cliente?>
    {
        public int Id { get; init; }
    }
}
