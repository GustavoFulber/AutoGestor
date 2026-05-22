using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class AddItemPecaCommand : IRequest<ItemPeca>
{
    public int ServicoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class AddItemPecaCommandHandler : IRequestHandler<AddItemPecaCommand, ItemPeca>
{
    private readonly IItemPecaRepository _itemRepo;
    private readonly IServicoRepository _servicoRepo;

    public AddItemPecaCommandHandler(IItemPecaRepository itemRepo, IServicoRepository servicoRepo)
    {
        _itemRepo = itemRepo;
        _servicoRepo = servicoRepo;
    }

    public async Task<ItemPeca> Handle(AddItemPecaCommand request, CancellationToken cancellationToken)
    {
        var servico = await _servicoRepo.GetByIdAsync(request.ServicoId)
            ?? throw new KeyNotFoundException("Serviço não encontrado.");
        if (servico.Status == StatusServico.Finalizado || servico.Status == StatusServico.Cancelado)
            throw new InvalidOperationException("Não é possível adicionar peças a uma OS finalizada ou cancelada.");
        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");
        if (request.ValorUnitario < 0)
            throw new InvalidOperationException("O valor unitário não pode ser negativo.");

        var totalAnterior = servico.ItensPeca?.Sum(i => i.Quantidade * i.ValorUnitario) ?? 0m;

        var item = new ItemPeca
        {
            ServicoId = request.ServicoId,
            Descricao = request.Descricao,
            Referencia = request.Referencia,
            Quantidade = request.Quantidade,
            ValorUnitario = request.ValorUnitario,
            Observacao = request.Observacao
        };
        await _itemRepo.AddAsync(item);

        servico.ValorPecas = totalAnterior + (request.Quantidade * request.ValorUnitario);
        servico.UpdatedAt = DateTime.UtcNow;
        await _servicoRepo.UpdateAsync(servico);

        return item;
    }
}
