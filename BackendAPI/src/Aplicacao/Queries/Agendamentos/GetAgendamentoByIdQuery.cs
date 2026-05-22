using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Agendamentos;

public class GetAgendamentoByIdQuery : IRequest<Agendamento?>
{
    public int Id { get; set; }
}

public class GetAgendamentoByIdQueryHandler : IRequestHandler<GetAgendamentoByIdQuery, Agendamento?>
{
    private readonly IAgendamentoRepository _repo;

    public GetAgendamentoByIdQueryHandler(IAgendamentoRepository repo) => _repo = repo;

    public async Task<Agendamento?> Handle(GetAgendamentoByIdQuery request, CancellationToken cancellationToken) =>
        await _repo.GetByIdAsync(request.Id);
}
