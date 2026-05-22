using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.PecasBase;

public class SearchPecasBaseQuery : IRequest<IEnumerable<PecaBase>>
{
    public string Busca { get; set; } = string.Empty;
    public int Limite { get; set; } = 10;
}

public class SearchPecasBaseQueryHandler : IRequestHandler<SearchPecasBaseQuery, IEnumerable<PecaBase>>
{
    private readonly IPecaBaseRepository _repository;

    public SearchPecasBaseQueryHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PecaBase>> Handle(SearchPecasBaseQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Busca))
            return Enumerable.Empty<PecaBase>();

        return await _repository.SearchAsync(request.Busca, request.Limite);
    }
}
