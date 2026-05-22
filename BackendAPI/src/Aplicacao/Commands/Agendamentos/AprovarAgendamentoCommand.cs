using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class AprovarAgendamentoCommand : IRequest<Agendamento>
{
    public int Id { get; set; }
}

public class AprovarAgendamentoCommandHandler : IRequestHandler<AprovarAgendamentoCommand, Agendamento>
{
    private readonly IAgendamentoRepository _repo;

    public AprovarAgendamentoCommandHandler(IAgendamentoRepository repo) => _repo = repo;

    public async Task<Agendamento> Handle(AprovarAgendamentoCommand request, CancellationToken cancellationToken)
    {
        var agendamento = await _repo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");
        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Não é possível aprovar um agendamento cancelado.");
        if (agendamento.Status == StatusAgendamento.Concluido)
            throw new InvalidOperationException("Agendamento já concluído.");

        agendamento.Status = StatusAgendamento.Aprovado;
        agendamento.UpdatedAt = DateTime.UtcNow;
        return await _repo.UpdateAsync(agendamento);
    }
}
