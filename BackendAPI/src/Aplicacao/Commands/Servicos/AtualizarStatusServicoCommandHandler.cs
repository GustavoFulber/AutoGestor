using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public class AtualizarStatusServicoCommandHandler : IRequestHandler<AtualizarStatusServicoCommand, Servico>
    {
        private readonly IServicoRepository _servicoRepository;

        public AtualizarStatusServicoCommandHandler(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public async Task<Servico> Handle(AtualizarStatusServicoCommand request, CancellationToken cancellationToken)
        {
            var servico = await _servicoRepository.GetByIdAsync(request.Id);
            if (servico == null)
                throw new KeyNotFoundException("Serviço não encontrado.");

            if (servico.Status == StatusServico.Cancelado)
                throw new InvalidOperationException("Não é possível alterar o status de um serviço cancelado.");

            if (servico.Status == StatusServico.Finalizado && request.NovoStatus != StatusServico.Cancelado)
                throw new InvalidOperationException("Um serviço finalizado só pode ser cancelado.");

            servico.Status = request.NovoStatus;
            servico.UpdatedAt = DateTime.UtcNow;

            if (request.NovoStatus == StatusServico.Finalizado)
                servico.DataConclusao = DateTime.UtcNow;

            return await _servicoRepository.UpdateAsync(servico);
        }
    }
}
