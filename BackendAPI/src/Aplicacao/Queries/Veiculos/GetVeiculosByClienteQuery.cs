using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public record GetVeiculosByClienteQuery : IRequest<IEnumerable<Veiculo>>
    {
        public int ClienteId { get; init; }
    }
}
