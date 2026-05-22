using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public class CriarSolicitacaoLgpdCommandHandler : IRequestHandler<CriarSolicitacaoLgpdCommand, int>
    {
        private readonly ISolicitacaoLgpdRepository _repository;

        public CriarSolicitacaoLgpdCommandHandler(ISolicitacaoLgpdRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> Handle(CriarSolicitacaoLgpdCommand request, CancellationToken cancellationToken)
        {
            var solicitacao = new SolicitacaoLgpd
            {
                UsuarioId = request.UsuarioId,
                TipoSolicitacao = request.TipoSolicitacao,
                Descricao = request.Descricao,
                Status = StatusSolicitacaoLgpd.Aberta,
                CriadoEm = DateTime.UtcNow
            };

            var resultado = await _repository.CriarAsync(solicitacao);
            return resultado.Id;
        }
    }
}
