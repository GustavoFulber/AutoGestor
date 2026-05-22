using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public record UpdateServicoCommand : IRequest<Servico>
    {
        public int Id { get; init; }
        public string DescricaoProblema { get; init; } = string.Empty;
        public string ServicosRealizados { get; init; } = string.Empty;
        public string PecasUtilizadas { get; init; } = string.Empty;
        public decimal ValorMaoDeObra { get; init; }
        public decimal ValorPecas { get; init; }
        public StatusServico Status { get; init; }
        public string Observacoes { get; init; } = string.Empty;
        public string ObservacoesCliente { get; init; } = string.Empty;
        public DateTime? DataConclusao { get; init; }
        public int? Quilometragem { get; init; }
    }
}
