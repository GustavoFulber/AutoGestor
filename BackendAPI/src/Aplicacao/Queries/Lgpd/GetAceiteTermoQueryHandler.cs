using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Lgpd
{
    public class GetAceiteTermoQueryHandler : IRequestHandler<GetAceiteTermoQuery, AceiteTermo?>
    {
        private readonly IAceiteTermoRepository _repository;

        public GetAceiteTermoQueryHandler(IAceiteTermoRepository repository)
        {
            _repository = repository;
        }

        public async Task<AceiteTermo?> Handle(GetAceiteTermoQuery request, CancellationToken cancellationToken)
        {
            return await _repository.ObterUltimoAceitePorUsuarioAsync(request.UsuarioId);
        }
    }
}
