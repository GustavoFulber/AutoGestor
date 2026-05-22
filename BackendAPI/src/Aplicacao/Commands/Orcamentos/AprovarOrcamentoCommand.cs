using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class AprovarOrcamentoCommand : IRequest<Orcamento>
{
    public int Id { get; set; }
}

public class AprovarOrcamentoCommandHandler : IRequestHandler<AprovarOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public AprovarOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Orcamento> Handle(AprovarOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.Cancelado)
            throw new InvalidOperationException("Não é possível aprovar um orçamento cancelado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS)
            throw new InvalidOperationException("Este orçamento já foi convertido em Ordem de Serviço.");

        if (!orcamento.ItensServico.Any() && !orcamento.ItensPeca.Any())
            throw new InvalidOperationException("Não é possível aprovar um orçamento sem itens.");

        orcamento.Status = StatusOrcamento.Aprovado;
        orcamento.UpdatedAt = DateTime.UtcNow;

        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
