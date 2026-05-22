using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Empresa;

public class GetEmpresaConfiguracaoQuery : IRequest<EmpresaConfiguracao?> { }

public class GetEmpresaConfiguracaoQueryHandler : IRequestHandler<GetEmpresaConfiguracaoQuery, EmpresaConfiguracao?>
{
    private readonly IEmpresaConfiguracaoRepository _repo;

    public GetEmpresaConfiguracaoQueryHandler(IEmpresaConfiguracaoRepository repo) => _repo = repo;

    public async Task<EmpresaConfiguracao?> Handle(GetEmpresaConfiguracaoQuery request, CancellationToken cancellationToken) =>
        await _repo.GetAsync();
}
