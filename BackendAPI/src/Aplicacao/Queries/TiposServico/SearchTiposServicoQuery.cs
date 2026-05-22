using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.TiposServico;

public class SearchTiposServicoQuery : IRequest<IEnumerable<TipoServico>>
{
    public string Busca { get; set; } = string.Empty;
    public int Limite { get; set; } = 10;
}

public class SearchTiposServicoQueryHandler : IRequestHandler<SearchTiposServicoQuery, IEnumerable<TipoServico>>
{
    private readonly ITipoServicoRepository _repository;

    public SearchTiposServicoQueryHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TipoServico>> Handle(SearchTiposServicoQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Busca))
            return Enumerable.Empty<TipoServico>();

        return await _repository.SearchAsync(request.Busca, request.Limite);
    }
}
