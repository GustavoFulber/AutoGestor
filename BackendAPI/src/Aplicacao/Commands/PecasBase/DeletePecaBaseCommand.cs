using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.PecasBase;

public class DeletePecaBaseCommand : IRequest<bool>
{
    public int Id { get; set; }
}

public class DeletePecaBaseCommandHandler : IRequestHandler<DeletePecaBaseCommand, bool>
{
    private readonly IPecaBaseRepository _repository;

    public DeletePecaBaseCommandHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeletePecaBaseCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(request.Id);
    }
}
