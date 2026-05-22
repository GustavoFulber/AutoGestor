using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class UpdateItemPecaCommand : IRequest<ItemPeca>
{
    public int Id { get; set; }
    public int ServicoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class UpdateItemPecaCommandHandler : IRequestHandler<UpdateItemPecaCommand, ItemPeca>
{
    private readonly IItemPecaRepository _itemRepo;
    private readonly IServicoRepository _servicoRepo;

    public UpdateItemPecaCommandHandler(IItemPecaRepository itemRepo, IServicoRepository servicoRepo)
    {
        _itemRepo = itemRepo;
        _servicoRepo = servicoRepo;
    }

    public async Task<ItemPeca> Handle(UpdateItemPecaCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Item de peça não encontrado.");
        if (item.ServicoId != request.ServicoId)
            throw new InvalidOperationException("O item não pertence ao serviço informado.");
        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");
        if (request.ValorUnitario < 0)
            throw new InvalidOperationException("O valor unitário não pode ser negativo.");

        item.Descricao = request.Descricao;
        item.Referencia = request.Referencia;
        item.Quantidade = request.Quantidade;
        item.ValorUnitario = request.ValorUnitario;
        item.Observacao = request.Observacao;
        await _itemRepo.UpdateAsync(item);

        var servico = await _servicoRepo.GetByIdAsync(request.ServicoId);
        if (servico != null)
        {
            servico.ValorPecas = servico.ItensPeca.Sum(i => i.Quantidade * i.ValorUnitario);
            servico.UpdatedAt = DateTime.UtcNow;
            await _servicoRepo.UpdateAsync(servico);
        }

        return item;
    }
}
