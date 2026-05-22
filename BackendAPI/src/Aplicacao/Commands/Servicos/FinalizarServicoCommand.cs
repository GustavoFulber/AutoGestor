using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class FinalizarServicoCommand : IRequest<Servico>
{
    public int Id { get; set; }
    public bool GerarMovimentacaoFinanceira { get; set; } = true;
}

public class FinalizarServicoCommandHandler : IRequestHandler<FinalizarServicoCommand, Servico>
{
    private readonly IServicoRepository _servicoRepo;
    private readonly IMovimentacaoFinanceiraRepository _movimentacaoRepo;

    public FinalizarServicoCommandHandler(
        IServicoRepository servicoRepo,
        IMovimentacaoFinanceiraRepository movimentacaoRepo)
    {
        _servicoRepo = servicoRepo;
        _movimentacaoRepo = movimentacaoRepo;
    }

    public async Task<Servico> Handle(FinalizarServicoCommand request, CancellationToken cancellationToken)
    {
        var servico = await _servicoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Serviço não encontrado.");
        if (servico.Status == StatusServico.Finalizado)
            throw new InvalidOperationException("O serviço já está finalizado.");
        if (servico.Status == StatusServico.Cancelado)
            throw new InvalidOperationException("Não é possível finalizar um serviço cancelado.");
        if (servico.ValorTotal <= 0 && !servico.ItensServico.Any() && !servico.ItensPeca.Any())
            throw new InvalidOperationException("Não é possível finalizar uma OS sem serviços ou peças.");

        servico.Status = StatusServico.Finalizado;
        servico.DataConclusao = DateTime.UtcNow;
        servico.UpdatedAt = DateTime.UtcNow;
        await _servicoRepo.UpdateAsync(servico);

        if (request.GerarMovimentacaoFinanceira && servico.ValorTotal > 0)
        {
            var movimentacaoExistente = servico.MovimentacoesFinanceiras
                .Any(m => m.Tipo == TipoMovimentacao.Entrada && m.ServicoId == servico.Id);

            if (!movimentacaoExistente)
            {
                var movimentacao = new MovimentacaoFinanceira
                {
                    Tipo = TipoMovimentacao.Entrada,
                    Categoria = CategoriaMovimentacao.Servico,
                    Descricao = $"OS #{servico.Id} - {servico.Cliente?.Nome ?? "Cliente"}",
                    Valor = servico.ValorTotal,
                    Data = DateTime.UtcNow,
                    ServicoId = servico.Id,
                    Observacoes = $"Finalização automática da OS #{servico.Id}"
                };
                await _movimentacaoRepo.AddAsync(movimentacao);
            }
        }

        return servico;
    }
}
