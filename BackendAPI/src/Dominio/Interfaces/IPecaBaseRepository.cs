using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IPecaBaseRepository
    {
        Task<IEnumerable<PecaBase>> GetAllAsync(string busca = "");
        Task<PecaBase?> GetByIdAsync(int id);
        Task<IEnumerable<PecaBase>> SearchAsync(string busca, int limite = 10);
        Task<PecaBase?> GetByNomeExatoAsync(string nome);
        Task<PecaBase> AddAsync(PecaBase peca);
        Task<PecaBase> UpdateAsync(PecaBase peca);
        Task<bool> DeleteAsync(int id);
    }
}
