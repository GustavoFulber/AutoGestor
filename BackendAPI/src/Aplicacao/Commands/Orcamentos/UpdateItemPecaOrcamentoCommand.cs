using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class UpdateItemPecaOrcamentoCommand : IRequest<ItemPecaOrcamento>
{
    public int Id { get; set; }
    public int OrcamentoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class UpdateItemPecaOrcamentoCommandHandler : IRequestHandler<UpdateItemPecaOrcamentoCommand, ItemPecaOrcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public UpdateItemPecaOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<ItemPecaOrcamento> Handle(UpdateItemPecaOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var item = orcamento.ItensPeca.FirstOrDefault(i => i.Id == request.Id)
            ?? throw new KeyNotFoundException("Item de peça não encontrado.");

        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");

        item.Descricao = request.Descricao;
        item.Referencia = request.Referencia;
        item.Quantidade = request.Quantidade;
        item.ValorUnitario = request.ValorUnitario;
        item.Observacao = request.Observacao;

        item = await _orcamentoRepo.UpdateItemPecaAsync(item);

        orcamento.RecalcularTotais();
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return item;
    }
}
