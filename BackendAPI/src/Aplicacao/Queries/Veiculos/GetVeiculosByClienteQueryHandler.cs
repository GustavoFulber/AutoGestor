using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public class GetVeiculosByClienteQueryHandler : IRequestHandler<GetVeiculosByClienteQuery, IEnumerable<Veiculo>>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public GetVeiculosByClienteQueryHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<IEnumerable<Veiculo>> Handle(GetVeiculosByClienteQuery request, CancellationToken cancellationToken)
        {
            return await _veiculoRepository.GetByClienteIdAsync(request.ClienteId);
        }
    }
}
