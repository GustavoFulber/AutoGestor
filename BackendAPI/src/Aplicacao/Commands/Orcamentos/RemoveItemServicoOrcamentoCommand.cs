using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class RemoveItemServicoOrcamentoCommand : IRequest<Unit>
{
    public int OrcamentoId { get; set; }
    public int ItemId { get; set; }
}

public class RemoveItemServicoOrcamentoCommandHandler : IRequestHandler<RemoveItemServicoOrcamentoCommand, Unit>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public RemoveItemServicoOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Unit> Handle(RemoveItemServicoOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var item = orcamento.ItensServico.FirstOrDefault(i => i.Id == request.ItemId)
            ?? throw new KeyNotFoundException("Item de serviço não encontrado.");

        await _orcamentoRepo.DeleteItemServicoAsync(request.ItemId);

        orcamento.ItensServico.Remove(item);
        orcamento.RecalcularTotais();
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return Unit.Value;
    }
}
