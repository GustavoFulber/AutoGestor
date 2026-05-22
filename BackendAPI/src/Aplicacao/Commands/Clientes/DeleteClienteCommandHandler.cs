using Aplicacao.Commands.Clientes;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public class DeleteClienteCommandHandler : IRequestHandler<DeleteClienteCommand, bool>
    {
        private readonly IClienteRepository _clienteRepository;

        public DeleteClienteCommandHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<bool> Handle(DeleteClienteCommand request, CancellationToken cancellationToken)
        {
            return await _clienteRepository.DeleteAsync(request.Id);
        }
    }
}
