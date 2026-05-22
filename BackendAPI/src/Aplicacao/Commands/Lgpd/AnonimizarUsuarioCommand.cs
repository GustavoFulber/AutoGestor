using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public record AnonimizarUsuarioCommand(int UsuarioId) : IRequest<bool>;
}
