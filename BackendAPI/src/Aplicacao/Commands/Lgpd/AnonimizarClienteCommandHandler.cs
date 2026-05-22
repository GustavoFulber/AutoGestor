using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public class AnonimizarClienteCommandHandler : IRequestHandler<AnonimizarClienteCommand, bool>
    {
        private readonly IClienteRepository _clienteRepository;

        public AnonimizarClienteCommandHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<bool> Handle(AnonimizarClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await _clienteRepository.GetByIdAsync(request.ClienteId);
            if (cliente is null || cliente.Anonimizado)
                return false;

            cliente.Nome = "Cliente Removido";
            cliente.Telefone = string.Empty;
            cliente.WhatsApp = string.Empty;
            cliente.CpfCnpj = string.Empty;
            cliente.Endereco = string.Empty;
            cliente.Observacoes = string.Empty;
            cliente.Ativo = false;
            cliente.Anonimizado = true;
            cliente.DataAnonimizacao = DateTime.UtcNow;
            cliente.UpdatedAt = DateTime.UtcNow;

            await _clienteRepository.UpdateAsync(cliente);
            return true;
        }
    }
}
