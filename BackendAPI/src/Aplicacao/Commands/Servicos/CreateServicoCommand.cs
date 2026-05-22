using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public record CreateServicoCommand : IRequest<Servico>
    {
        public int ClienteId { get; init; }
        public int VeiculoId { get; init; }
        public string DescricaoProblema { get; init; } = string.Empty;
        public string ServicosRealizados { get; init; } = string.Empty;
        public string PecasUtilizadas { get; init; } = string.Empty;
        public decimal ValorMaoDeObra { get; init; }
        public decimal ValorPecas { get; init; }
        public string Observacoes { get; init; } = string.Empty;
    }
}
