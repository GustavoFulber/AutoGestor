using MediatR;

namespace Aplicacao.Commands.Clientes
{
    public record DeleteClienteCommand : IRequest<bool>
    {
        public int Id { get; init; }
    }
}
