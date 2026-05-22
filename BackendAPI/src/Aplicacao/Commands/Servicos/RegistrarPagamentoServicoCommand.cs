using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos;

public class RegistrarPagamentoServicoCommand : IRequest<MovimentacaoFinanceira>
{
    public int Id { get; set; }
    public decimal? Valor { get; set; }
    public string? Observacoes { get; set; }
}

public class RegistrarPagamentoServicoCommandHandler : IRequestHandler<RegistrarPagamentoServicoCommand, MovimentacaoFinanceira>
{
    private readonly IServicoRepository _servicoRepo;
    private readonly IMovimentacaoFinanceiraRepository _movimentacaoRepo;

    public RegistrarPagamentoServicoCommandHandler(
        IServicoRepository servicoRepo,
        IMovimentacaoFinanceiraRepository movimentacaoRepo)
    {
        _servicoRepo = servicoRepo;
        _movimentacaoRepo = movimentacaoRepo;
    }

    public async Task<MovimentacaoFinanceira> Handle(RegistrarPagamentoServicoCommand request, CancellationToken cancellationToken)
    {
        var servico = await _servicoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Serviço não encontrado.");

        var valor = request.Valor ?? servico.ValorTotal;
        if (valor <= 0)
            throw new InvalidOperationException("Não é possível registrar pagamento com valor zero.");

        var movimentacao = new MovimentacaoFinanceira
        {
            Tipo = TipoMovimentacao.Entrada,
            Categoria = CategoriaMovimentacao.Servico,
            Descricao = $"OS #{servico.Id} - {servico.Cliente?.Nome ?? "Cliente"}",
            Valor = valor,
            Data = DateTime.UtcNow,
            ServicoId = servico.Id,
            Observacoes = request.Observacoes ?? $"Pagamento da OS #{servico.Id}"
        };

        await _movimentacaoRepo.AddAsync(movimentacao);
        return movimentacao;
    }
}
