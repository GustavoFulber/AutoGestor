using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.PecasBase;

public class GetPecaBaseByIdQuery : IRequest<PecaBase?>
{
    public int Id { get; set; }
}

public class GetPecaBaseByIdQueryHandler : IRequestHandler<GetPecaBaseByIdQuery, PecaBase?>
{
    private readonly IPecaBaseRepository _repository;

    public GetPecaBaseByIdQueryHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<PecaBase?> Handle(GetPecaBaseByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id);
    }
}
