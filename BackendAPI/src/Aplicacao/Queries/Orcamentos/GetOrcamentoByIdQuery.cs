using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Orcamentos;

public record GetOrcamentoByIdQuery : IRequest<Orcamento?>
{
    public int Id { get; init; }
}

public class GetOrcamentoByIdQueryHandler : IRequestHandler<GetOrcamentoByIdQuery, Orcamento?>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public GetOrcamentoByIdQueryHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Orcamento?> Handle(GetOrcamentoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _orcamentoRepo.GetByIdAsync(request.Id);
    }
}
