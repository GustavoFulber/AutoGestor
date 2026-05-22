using Aplicacao.Queries.Clientes;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Clientes
{
    public class GetAllClientesQueryHandler : IRequestHandler<GetAllClientesQuery, IEnumerable<Cliente>>
    {
        private readonly IClienteRepository _clienteRepository;

        public GetAllClientesQueryHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<IEnumerable<Cliente>> Handle(GetAllClientesQuery request, CancellationToken cancellationToken)
        {
            if (request.ApenasAtivos)
            {
                return await _clienteRepository.GetActiveAsync();
            }

            return await _clienteRepository.GetAllAsync();
        }
    }
}
