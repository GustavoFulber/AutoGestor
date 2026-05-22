using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Agendamentos;

public class GetAllAgendamentosQuery : IRequest<IEnumerable<Agendamento>>
{
    public StatusAgendamento? Status { get; set; }
    public DateTime? Data { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string? ClienteNome { get; set; }
    public string? Placa { get; set; }
    public string? TipoServico { get; set; }
}

public class GetAllAgendamentosQueryHandler : IRequestHandler<GetAllAgendamentosQuery, IEnumerable<Agendamento>>
{
    private readonly IAgendamentoRepository _repo;

    public GetAllAgendamentosQueryHandler(IAgendamentoRepository repo) => _repo = repo;

    public async Task<IEnumerable<Agendamento>> Handle(GetAllAgendamentosQuery request, CancellationToken cancellationToken)
    {
        bool temFiltroAvancado = request.DataInicio.HasValue
            || request.DataFim.HasValue
            || !string.IsNullOrWhiteSpace(request.ClienteNome)
            || !string.IsNullOrWhiteSpace(request.Placa)
            || !string.IsNullOrWhiteSpace(request.TipoServico);

        if (temFiltroAvancado)
            return await _repo.GetByFiltrosAsync(
                request.DataInicio,
                request.DataFim,
                request.Status,
                request.ClienteNome,
                request.Placa,
                request.TipoServico);

        if (request.Data.HasValue)
            return await _repo.GetByDataAsync(request.Data.Value);

        if (request.Status.HasValue)
            return await _repo.GetByStatusAsync(request.Status.Value);

        return await _repo.GetAllAsync();
    }
}
