using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class CancelarAgendamentoCommand : IRequest<Agendamento>
{
    public int Id { get; set; }
    public string Motivo { get; set; } = string.Empty;
}

public class CancelarAgendamentoCommandHandler : IRequestHandler<CancelarAgendamentoCommand, Agendamento>
{
    private readonly IAgendamentoRepository _repo;

    public CancelarAgendamentoCommandHandler(IAgendamentoRepository repo) => _repo = repo;

    public async Task<Agendamento> Handle(CancelarAgendamentoCommand request, CancellationToken cancellationToken)
    {
        var agendamento = await _repo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");
        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Agendamento já cancelado.");
        if (agendamento.Status == StatusAgendamento.Concluido)
            throw new InvalidOperationException("Não é possível cancelar um agendamento concluído.");

        agendamento.Status = StatusAgendamento.Cancelado;
        agendamento.UpdatedAt = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Motivo))
            agendamento.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
                ? request.Motivo
                : $"{agendamento.Observacoes} | Cancelamento: {request.Motivo}";

        return await _repo.UpdateAsync(agendamento);
    }
}
