using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Lgpd
{
    public class GetSolicitacoesLgpdQueryHandler : IRequestHandler<GetSolicitacoesLgpdQuery, IEnumerable<SolicitacaoLgpd>>
    {
        private readonly ISolicitacaoLgpdRepository _repository;

        public GetSolicitacoesLgpdQueryHandler(ISolicitacaoLgpdRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SolicitacaoLgpd>> Handle(GetSolicitacoesLgpdQuery request, CancellationToken cancellationToken)
        {
            if (request.UsuarioId.HasValue)
                return await _repository.ListarPorUsuarioAsync(request.UsuarioId.Value);

            return await _repository.ListarTodasAsync();
        }
    }
}
