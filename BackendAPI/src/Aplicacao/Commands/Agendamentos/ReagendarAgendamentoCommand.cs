using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class ReagendarAgendamentoCommand : IRequest<Agendamento>
{
    public int Id { get; set; }
    public DateTime NovaData { get; set; }
    public string NovoHorario { get; set; } = string.Empty;
    public string Observacao { get; set; } = string.Empty;
}

public class ReagendarAgendamentoCommandHandler : IRequestHandler<ReagendarAgendamentoCommand, Agendamento>
{
    private readonly IAgendamentoRepository _repo;

    public ReagendarAgendamentoCommandHandler(IAgendamentoRepository repo) => _repo = repo;

    public async Task<Agendamento> Handle(ReagendarAgendamentoCommand request, CancellationToken cancellationToken)
    {
        var agendamento = await _repo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");
        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Não é possível reagendar um agendamento cancelado.");
        if (agendamento.Status == StatusAgendamento.Concluido)
            throw new InvalidOperationException("Não é possível reagendar um agendamento concluído.");
        var novaDataLocal = request.NovaData.Kind == DateTimeKind.Utc
            ? request.NovaData.ToLocalTime().Date
            : request.NovaData.Date;
        if (novaDataLocal < DateTime.Today)
            throw new InvalidOperationException("A nova data não pode ser no passado.");

        agendamento.DataDesejada = request.NovaData;
        agendamento.HorarioDesejado = request.NovoHorario;
        agendamento.Status = StatusAgendamento.Reagendado;
        agendamento.UpdatedAt = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Observacao))
            agendamento.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
                ? request.Observacao
                : $"{agendamento.Observacoes} | Reagendamento: {request.Observacao}";

        return await _repo.UpdateAsync(agendamento);
    }
}
