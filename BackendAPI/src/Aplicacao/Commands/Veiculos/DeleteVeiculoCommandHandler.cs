using Aplicacao.Commands.Veiculos;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Veiculos
{
    public class DeleteVeiculoCommandHandler : IRequestHandler<DeleteVeiculoCommand, bool>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public DeleteVeiculoCommandHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<bool> Handle(DeleteVeiculoCommand request, CancellationToken cancellationToken)
        {
            return await _veiculoRepository.DeleteAsync(request.Id);
        }
    }
}
