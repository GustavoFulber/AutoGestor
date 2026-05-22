using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Orcamentos;

public class GetAllOrcamentosQueryHandler : IRequestHandler<GetAllOrcamentosQuery, IEnumerable<Orcamento>>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public GetAllOrcamentosQueryHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<IEnumerable<Orcamento>> Handle(GetAllOrcamentosQuery request, CancellationToken cancellationToken)
    {
        if (request.ClienteId.HasValue)
            return await _orcamentoRepo.GetByClienteIdAsync(request.ClienteId.Value);

        if (request.Status.HasValue)
            return await _orcamentoRepo.GetByStatusAsync(request.Status.Value);

        return await _orcamentoRepo.GetAllAsync(request.IncluirArquivados);
    }
}
