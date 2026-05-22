using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.TiposServico;

public class GetTipoServicoByIdQuery : IRequest<TipoServico?>
{
    public int Id { get; set; }
}

public class GetTipoServicoByIdQueryHandler : IRequestHandler<GetTipoServicoByIdQuery, TipoServico?>
{
    private readonly ITipoServicoRepository _repository;

    public GetTipoServicoByIdQueryHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<TipoServico?> Handle(GetTipoServicoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id);
    }
}
