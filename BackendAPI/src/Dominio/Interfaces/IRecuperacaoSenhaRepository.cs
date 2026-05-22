using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IRecuperacaoSenhaRepository
    {
        Task<RecuperacaoSenha> AddAsync(RecuperacaoSenha recuperacao);
        Task<RecuperacaoSenha?> GetByTokenHashAsync(string tokenHash);
        Task InvalidarTokensDoUsuarioAsync(int usuarioId);
        Task MarcarComoUtilizadoAsync(int id);
    }
}
