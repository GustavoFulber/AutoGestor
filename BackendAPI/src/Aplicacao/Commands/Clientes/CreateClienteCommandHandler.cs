using Aplicacao.Commands.Clientes;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Cliente>
    {
        private readonly IClienteRepository _clienteRepository;

        public CreateClienteCommandHandler(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Cliente> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.CpfCnpj))
            {
                var clienteExistente = await _clienteRepository.GetByCpfCnpjAsync(request.CpfCnpj);
                if (clienteExistente != null)
                    throw new InvalidOperationException("Já existe um cliente cadastrado com este CPF/CNPJ.");
            }

            var cliente = new Cliente
            {
                Nome = request.Nome,
                Telefone = request.Telefone,
                WhatsApp = request.WhatsApp,
                CpfCnpj = request.CpfCnpj,
                Endereco = request.Endereco,
                Observacoes = request.Observacoes,
                Ativo = true
            };

            return await _clienteRepository.AddAsync(cliente);
        }
    }
}
