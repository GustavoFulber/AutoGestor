using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public record UpdateClienteCommand : IRequest<Cliente>
    {
        public int Id { get; init; }
        public string Nome { get; init; } = string.Empty;
        public string Telefone { get; init; } = string.Empty;
        public string WhatsApp { get; init; } = string.Empty;
        public string CpfCnpj { get; init; } = string.Empty;
        public string Endereco { get; init; } = string.Empty;
        public string Observacoes { get; init; } = string.Empty;
        public bool Ativo { get; init; }
    }
}
