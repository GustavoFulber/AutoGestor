using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public record GetVeiculoByIdQuery : IRequest<Veiculo?>
    {
        public int Id { get; init; }
    }
}
