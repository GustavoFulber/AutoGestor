using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public class ResponderSolicitacaoLgpdCommandHandler : IRequestHandler<ResponderSolicitacaoLgpdCommand, bool>
    {
        private readonly ISolicitacaoLgpdRepository _repository;

        public ResponderSolicitacaoLgpdCommandHandler(ISolicitacaoLgpdRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(ResponderSolicitacaoLgpdCommand request, CancellationToken cancellationToken)
        {
            var solicitacao = await _repository.ObterPorIdAsync(request.SolicitacaoId);
            if (solicitacao is null)
                return false;

            solicitacao.Status = request.NovoStatus;
            solicitacao.Resposta = request.Resposta;
            solicitacao.AtualizadoEm = DateTime.UtcNow;

            if (request.NovoStatus == StatusSolicitacaoLgpd.Concluida ||
                request.NovoStatus == StatusSolicitacaoLgpd.RecusadaJustificadamente)
            {
                solicitacao.ConcluidoEm = DateTime.UtcNow;
            }

            await _repository.AtualizarAsync(solicitacao);
            return true;
        }
    }
}
