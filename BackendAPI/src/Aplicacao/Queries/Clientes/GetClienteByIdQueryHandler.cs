using Aplicacao.Queries.Clientes;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Clientes
{
    public class GetClienteByIdQueryHandler : IRequestHandler<GetClienteByIdQuery, Cliente?>
    {
        private readonly IClienteRepository _clienteRepository;

        public GetClienteByIdQueryHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Cliente?> Handle(GetClienteByIdQuery request, CancellationToken cancellationToken)
        {
            return await _clienteRepository.GetByIdAsync(request.Id);
        }
    }
}
