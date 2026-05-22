using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public class GetAllVeiculosQueryHandler : IRequestHandler<GetAllVeiculosQuery, IEnumerable<Veiculo>>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public GetAllVeiculosQueryHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<IEnumerable<Veiculo>> Handle(GetAllVeiculosQuery request, CancellationToken cancellationToken)
        {
            if (request.ApenasAtivos)
            {
                return await _veiculoRepository.GetActiveAsync();
            }

            return await _veiculoRepository.GetAllAsync();
        }
    }
}
