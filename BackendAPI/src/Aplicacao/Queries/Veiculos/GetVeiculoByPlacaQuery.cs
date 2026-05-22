using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public record GetVeiculoByPlacaQuery : IRequest<Veiculo?>
    {
        public string Placa { get; init; } = string.Empty;
    }
}
