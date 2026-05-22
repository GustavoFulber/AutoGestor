using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Veiculos
{
    public class GetVeiculoByIdQueryHandler : IRequestHandler<GetVeiculoByIdQuery, Veiculo?>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public GetVeiculoByIdQueryHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Veiculo?> Handle(GetVeiculoByIdQuery request, CancellationToken cancellationToken)
        {
            return await _veiculoRepository.GetByIdAsync(request.Id);
        }
    }
}
