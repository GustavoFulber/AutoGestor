using Dominio.Entities;
using MediatR;

namespace Aplicacao.Queries.Orcamentos;

public record GetAllOrcamentosQuery : IRequest<IEnumerable<Orcamento>>
{
    public int? ClienteId { get; init; }
    public StatusOrcamento? Status { get; init; }
    public DateTime? DataInicio { get; init; }
    public DateTime? DataFim { get; init; }
    public bool IncluirArquivados { get; init; } = false;
}
