using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Servicos
{
    public class GetAllServicosQueryHandler : IRequestHandler<GetAllServicosQuery, IEnumerable<Servico>>
    {
        private readonly IServicoRepository _servicoRepository;

        public GetAllServicosQueryHandler(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public async Task<IEnumerable<Servico>> Handle(GetAllServicosQuery request, CancellationToken cancellationToken)
        {
            if (request.ClienteId.HasValue)
                return await _servicoRepository.GetByClienteIdAsync(request.ClienteId.Value);

            if (request.VeiculoId.HasValue)
                return await _servicoRepository.GetByVeiculoIdAsync(request.VeiculoId.Value);

            if (request.Status.HasValue)
                return await _servicoRepository.GetByStatusAsync(request.Status.Value);

            if (request.DataInicio.HasValue && request.DataFim.HasValue)
                return await _servicoRepository.GetByPeriodoAsync(request.DataInicio.Value, request.DataFim.Value);

            return await _servicoRepository.GetAllAsync();
        }
    }
}
