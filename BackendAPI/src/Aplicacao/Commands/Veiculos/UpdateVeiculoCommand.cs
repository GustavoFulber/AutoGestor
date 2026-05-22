using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Veiculos
{
    public record UpdateVeiculoCommand : IRequest<Veiculo>
    {
        public int Id { get; init; }
        public int ClienteId { get; init; }
        public string Placa { get; init; } = string.Empty;
        public string Marca { get; init; } = string.Empty;
        public string Modelo { get; init; } = string.Empty;
        public int Ano { get; init; }
        public string Cor { get; init; } = string.Empty;
        public int QuilometragemAtual { get; init; }
        public string Observacoes { get; init; } = string.Empty;
        public bool Ativo { get; init; }
    }
}
