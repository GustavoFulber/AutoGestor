using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public record CreateClienteCommand : IRequest<Cliente>
    {
        public string Nome { get; init; } = string.Empty;
        public string Telefone { get; init; } = string.Empty;
        public string WhatsApp { get; init; } = string.Empty;
        public string CpfCnpj { get; init; } = string.Empty;
        public string Endereco { get; init; } = string.Empty;
        public string Observacoes { get; init; } = string.Empty;
    }
}
