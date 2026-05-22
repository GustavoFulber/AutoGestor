using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Servicos
{
    public record GetAllServicosQuery : IRequest<IEnumerable<Servico>>
    {
        public int? ClienteId { get; init; }
        public int? VeiculoId { get; init; }
        public StatusServico? Status { get; init; }
        public DateTime? DataInicio { get; init; }
        public DateTime? DataFim { get; init; }
    }
}
