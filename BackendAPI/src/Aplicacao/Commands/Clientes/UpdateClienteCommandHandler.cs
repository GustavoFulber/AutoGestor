using Aplicacao.Commands.Clientes;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public class UpdateClienteCommandHandler : IRequestHandler<UpdateClienteCommand, Cliente>
    {
        private readonly IClienteRepository _clienteRepository;

        public UpdateClienteCommandHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Cliente> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await _clienteRepository.GetByIdAsync(request.Id);
            if (cliente == null)
            {
                throw new KeyNotFoundException("Cliente não encontrado.");
            }

            // Verificar se já existe outro cliente com mesmo CPF/CNPJ
            var clienteExistente = await _clienteRepository.GetByCpfCnpjAsync(request.CpfCnpj);
            if (clienteExistente != null && clienteExistente.Id != request.Id)
            {
                throw new InvalidOperationException("Já existe outro cliente cadastrado com este CPF/CNPJ.");
            }

            cliente.Nome = request.Nome;
            cliente.Telefone = request.Telefone;
            cliente.WhatsApp = request.WhatsApp;
            cliente.CpfCnpj = request.CpfCnpj;
            cliente.Endereco = request.Endereco;
            cliente.Observacoes = request.Observacoes;
            cliente.Ativo = request.Ativo;
            cliente.UpdatedAt = DateTime.UtcNow;

            return await _clienteRepository.UpdateAsync(cliente);
        }
    }
}
