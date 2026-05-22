using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public class DeleteServicoCommandHandler : IRequestHandler<DeleteServicoCommand, bool>
    {
        private readonly IServicoRepository _servicoRepository;

        public DeleteServicoCommandHandler(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public async Task<bool> Handle(DeleteServicoCommand request, CancellationToken cancellationToken)
        {
            var servico = await _servicoRepository.GetByIdAsync(request.Id);
            if (servico == null)
                throw new KeyNotFoundException("Serviço não encontrado.");

            if (servico.MovimentacoesFinanceiras.Any())
                throw new InvalidOperationException("Não é possível excluir um serviço que possui movimentações financeiras vinculadas.");

            return await _servicoRepository.DeleteAsync(request.Id);
        }
    }
}
