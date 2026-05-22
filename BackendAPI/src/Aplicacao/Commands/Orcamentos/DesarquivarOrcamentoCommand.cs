using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class DesarquivarOrcamentoCommand : IRequest<Orcamento>
{
    public int Id { get; set; }
}

public class DesarquivarOrcamentoCommandHandler : IRequestHandler<DesarquivarOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public DesarquivarOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Orcamento> Handle(DesarquivarOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (!orcamento.Arquivado)
            throw new InvalidOperationException("Este orçamento não está arquivado.");

        orcamento.Arquivado = false;
        orcamento.UpdatedAt = DateTime.UtcNow;

        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
