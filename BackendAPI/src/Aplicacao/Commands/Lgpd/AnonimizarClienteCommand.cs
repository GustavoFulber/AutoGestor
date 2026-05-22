using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public record AnonimizarClienteCommand(int ClienteId) : IRequest<bool>;
}
