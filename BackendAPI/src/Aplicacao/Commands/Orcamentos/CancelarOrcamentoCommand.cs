using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class CancelarOrcamentoCommand : IRequest<Orcamento>
{
    public int Id { get; set; }
}

public class CancelarOrcamentoCommandHandler : IRequestHandler<CancelarOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;

    public CancelarOrcamentoCommandHandler(IOrcamentoRepository orcamentoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
    }

    public async Task<Orcamento> Handle(CancelarOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS)
            throw new InvalidOperationException("Não é possível cancelar um orçamento já convertido em Ordem de Serviço.");

        orcamento.Status = StatusOrcamento.Cancelado;
        orcamento.UpdatedAt = DateTime.UtcNow;

        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
