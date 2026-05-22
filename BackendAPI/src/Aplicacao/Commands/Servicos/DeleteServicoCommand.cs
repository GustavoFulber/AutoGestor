using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public record DeleteServicoCommand : IRequest<bool>
    {
        public int Id { get; init; }
    }
}
