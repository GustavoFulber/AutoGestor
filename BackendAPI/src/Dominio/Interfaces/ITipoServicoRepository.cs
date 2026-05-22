using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface ITipoServicoRepository
    {
        Task<IEnumerable<TipoServico>> GetAllAsync(string busca = "");
        Task<TipoServico?> GetByIdAsync(int id);
        Task<IEnumerable<TipoServico>> SearchAsync(string busca, int limite = 10);
        Task<TipoServico?> GetByNomeExatoAsync(string nome);
        Task<TipoServico> AddAsync(TipoServico tipo);
        Task<TipoServico> UpdateAsync(TipoServico tipo);
        Task<bool> DeleteAsync(int id);
    }
}
