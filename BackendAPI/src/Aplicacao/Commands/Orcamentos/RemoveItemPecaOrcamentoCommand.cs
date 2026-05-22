using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class RemoveItemPecaOrcamentoCommand : IRequest<Unit>
{
    public int OrcamentoId { get; set; }
    public int ItemId { get; set; }
}

public class RemoveItemPecaOrcamentoCommandHandler : IRequestHandler<RemoveItemPecaOrcamentoCommand, Unit>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public RemoveItemPecaOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Unit> Handle(RemoveItemPecaOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var item = orcamento.ItensPeca.FirstOrDefault(i => i.Id == request.ItemId)
            ?? throw new KeyNotFoundException("Item de peça não encontrado.");

        await _orcamentoRepo.DeleteItemPecaAsync(request.ItemId);

        orcamento.ItensPeca.Remove(item);
        orcamento.RecalcularTotais();
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return Unit.Value;
    }
}
