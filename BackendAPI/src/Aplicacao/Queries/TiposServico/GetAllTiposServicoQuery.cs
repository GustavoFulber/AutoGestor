using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.TiposServico;

public class GetAllTiposServicoQuery : IRequest<IEnumerable<TipoServico>>
{
    public string Busca { get; set; } = string.Empty;
}

public class GetAllTiposServicoQueryHandler : IRequestHandler<GetAllTiposServicoQuery, IEnumerable<TipoServico>>
{
    private readonly ITipoServicoRepository _repository;

    public GetAllTiposServicoQueryHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TipoServico>> Handle(GetAllTiposServicoQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(request.Busca);
    }
}
