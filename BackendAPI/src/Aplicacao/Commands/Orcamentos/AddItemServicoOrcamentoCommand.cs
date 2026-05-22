using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class AddItemServicoOrcamentoCommand : IRequest<ItemServicoOrcamento>
{
    public int OrcamentoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class AddItemServicoOrcamentoCommandHandler : IRequestHandler<AddItemServicoOrcamentoCommand, ItemServicoOrcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public AddItemServicoOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<ItemServicoOrcamento> Handle(AddItemServicoOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS || orcamento.Status == StatusOrcamento.Cancelado)
            throw new InvalidOperationException("Não é possível adicionar itens a um orçamento convertido ou cancelado.");

        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");

        if (request.ValorUnitario < 0)
            throw new InvalidOperationException("O valor unitário não pode ser negativo.");

        var item = new ItemServicoOrcamento
        {
            OrcamentoId = request.OrcamentoId,
            Descricao = request.Descricao,
            Quantidade = request.Quantidade,
            ValorUnitario = request.ValorUnitario,
            Observacao = request.Observacao
        };

        item = await _orcamentoRepo.AddItemServicoAsync(item);

        orcamento.ItensServico.Add(item);
        orcamento.RecalcularTotais();
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return item;
    }
}
