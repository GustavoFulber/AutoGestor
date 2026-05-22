using Dominio.Entities;

namespace Dominio.Services
{
    public interface IAuthService
    {
        Task<string> GenerateTokenAsync(Usuario usuario);
        Task<Usuario?> ValidateTokenAsync(string token);
        Task<string> HashPasswordAsync(string password);
        Task<bool> VerifyPasswordAsync(string password, string hash);
    }
}
