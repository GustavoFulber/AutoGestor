using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class AddItemPecaOrcamentoCommand : IRequest<ItemPecaOrcamento>
{
    public int OrcamentoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class AddItemPecaOrcamentoCommandHandler : IRequestHandler<AddItemPecaOrcamentoCommand, ItemPecaOrcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public AddItemPecaOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<ItemPecaOrcamento> Handle(AddItemPecaOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS || orcamento.Status == StatusOrcamento.Cancelado)
            throw new InvalidOperationException("Não é possível adicionar itens a um orçamento convertido ou cancelado.");

        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");

        if (request.ValorUnitario < 0)
            throw new InvalidOperationException("O valor unitário não pode ser negativo.");

        var item = new ItemPecaOrcamento
        {
            OrcamentoId = request.OrcamentoId,
            Descricao = request.Descricao,
            Referencia = request.Referencia,
            Quantidade = request.Quantidade,
            ValorUnitario = request.ValorUnitario,
            Observacao = request.Observacao
        };

        item = await _orcamentoRepo.AddItemPecaAsync(item);

        orcamento.ItensPeca.Add(item);
        orcamento.RecalcularTotais();
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return item;
    }
}
