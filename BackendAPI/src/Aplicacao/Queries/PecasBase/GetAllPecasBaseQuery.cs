using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.PecasBase;

public class GetAllPecasBaseQuery : IRequest<IEnumerable<PecaBase>>
{
    public string Busca { get; set; } = string.Empty;
}

public class GetAllPecasBaseQueryHandler : IRequestHandler<GetAllPecasBaseQuery, IEnumerable<PecaBase>>
{
    private readonly IPecaBaseRepository _repository;

    public GetAllPecasBaseQueryHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PecaBase>> Handle(GetAllPecasBaseQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(request.Busca);
    }
}
