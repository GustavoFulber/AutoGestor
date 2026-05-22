using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public record GetAllVeiculosQuery : IRequest<IEnumerable<Veiculo>>
    {
        public bool ApenasAtivos { get; init; } = false;
    }
}
