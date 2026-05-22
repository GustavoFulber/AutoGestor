using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class DeleteItemPecaCommand : IRequest<Unit>
{
    public int Id { get; set; }
    public int ServicoId { get; set; }
}

public class DeleteItemPecaCommandHandler : IRequestHandler<DeleteItemPecaCommand, Unit>
{
    private readonly IItemPecaRepository _itemRepo;
    private readonly IServicoRepository _servicoRepo;

    public DeleteItemPecaCommandHandler(IItemPecaRepository itemRepo, IServicoRepository servicoRepo)
    {
        _itemRepo = itemRepo;
        _servicoRepo = servicoRepo;
    }

    public async Task<Unit> Handle(DeleteItemPecaCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Item de peça não encontrado.");
        if (item.ServicoId != request.ServicoId)
            throw new InvalidOperationException("O item não pertence ao serviço informado.");

        await _itemRepo.DeleteAsync(request.Id);

        var servico = await _servicoRepo.GetByIdAsync(request.ServicoId);
        if (servico != null)
        {
            servico.ValorPecas = servico.ItensPeca.Sum(i => i.Quantidade * i.ValorUnitario);
            servico.UpdatedAt = DateTime.UtcNow;
            await _servicoRepo.UpdateAsync(servico);
        }

        return Unit.Value;
    }
}
