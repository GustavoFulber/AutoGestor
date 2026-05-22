using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class ArquivarOrcamentoCommand : IRequest<Orcamento>
{
    public int Id { get; set; }
}

public class ArquivarOrcamentoCommandHandler : IRequestHandler<ArquivarOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public ArquivarOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Orcamento> Handle(ArquivarOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status != StatusOrcamento.Cancelado &&
            orcamento.Status != StatusOrcamento.Reprovado &&
            orcamento.Status != StatusOrcamento.Vencido)
            throw new InvalidOperationException("Apenas orçamentos cancelados, reprovados ou vencidos podem ser arquivados.");

        orcamento.Arquivado = true;
        orcamento.UpdatedAt = DateTime.UtcNow;

        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
