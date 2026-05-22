using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.TiposServico;

public class DeleteTipoServicoCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class DeleteTipoServicoCommandHandler : IRequestHandler<DeleteTipoServicoCommand, bool>
{
    private readonly ITipoServicoRepository _repository;

    public DeleteTipoServicoCommandHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteTipoServicoCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(request.Id);
    }
}
