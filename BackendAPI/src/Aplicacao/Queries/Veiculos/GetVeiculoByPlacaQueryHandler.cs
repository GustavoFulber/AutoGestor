using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public class GetVeiculoByPlacaQueryHandler : IRequestHandler<GetVeiculoByPlacaQuery, Veiculo?>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public GetVeiculoByPlacaQueryHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Veiculo?> Handle(GetVeiculoByPlacaQuery request, CancellationToken cancellationToken)
        {
            return await _veiculoRepository.GetByPlacaAsync(request.Placa);
        }
    }
}
