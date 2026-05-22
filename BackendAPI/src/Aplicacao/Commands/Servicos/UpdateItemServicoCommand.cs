using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class UpdateItemServicoCommand : IRequest<ItemServico>
{
    public int Id { get; set; }
    public int ServicoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public string Observacao { get; set; } = string.Empty;
}

public class UpdateItemServicoCommandHandler : IRequestHandler<UpdateItemServicoCommand, ItemServico>
{
    private readonly IItemServicoRepository _itemRepo;
    private readonly IServicoRepository _servicoRepo;

    public UpdateItemServicoCommandHandler(IItemServicoRepository itemRepo, IServicoRepository servicoRepo)
    {
        _itemRepo = itemRepo;
        _servicoRepo = servicoRepo;
    }

    public async Task<ItemServico> Handle(UpdateItemServicoCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Item de serviço não encontrado.");
        if (item.ServicoId != request.ServicoId)
            throw new InvalidOperationException("O item não pertence ao serviço informado.");
        if (request.Quantidade <= 0)
            throw new InvalidOperationException("A quantidade deve ser maior que zero.");
        if (request.ValorUnitario < 0)
            throw new InvalidOperationException("O valor unitário não pode ser negativo.");

        item.Descricao = request.Descricao;
        item.Quantidade = request.Quantidade;
        item.ValorUnitario = request.ValorUnitario;
        item.Observacao = request.Observacao;
        await _itemRepo.UpdateAsync(item);

        var servico = await _servicoRepo.GetByIdAsync(request.ServicoId);
        if (servico != null)
        {
            servico.ValorMaoDeObra = servico.ItensServico.Sum(i => i.Quantidade * i.ValorUnitario);
            servico.UpdatedAt = DateTime.UtcNow;
            await _servicoRepo.UpdateAsync(servico);
        }

        return item;
    }
}
