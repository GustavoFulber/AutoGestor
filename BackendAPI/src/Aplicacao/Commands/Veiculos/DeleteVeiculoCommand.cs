using MediatR;

namespace Aplicacao.Commands.Veiculos
{
    public record DeleteVeiculoCommand : IRequest<bool>
    {
        public int Id { get; init; }
    }
}
