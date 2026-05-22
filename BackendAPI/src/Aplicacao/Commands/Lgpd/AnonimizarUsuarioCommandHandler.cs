using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Lgpd
{
    public class AnonimizarUsuarioCommandHandler : IRequestHandler<AnonimizarUsuarioCommand, bool>
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AnonimizarUsuarioCommandHandler(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<bool> Handle(AnonimizarUsuarioCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(request.UsuarioId);
            if (usuario is null || usuario.Anonimizado)
                return false;

            usuario.Nome = "Usuário Removido";
            usuario.Email = $"removido_{usuario.Id}@anonimizado.interno";
            usuario.SenhaHash = string.Empty;
            usuario.Ativo = false;
            usuario.Anonimizado = true;
            usuario.DataAnonimizacao = DateTime.UtcNow;
            usuario.UpdatedAt = DateTime.UtcNow;

            await _usuarioRepository.UpdateAsync(usuario);
            return true;
        }
    }
}
