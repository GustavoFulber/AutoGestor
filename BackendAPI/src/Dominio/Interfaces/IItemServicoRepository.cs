using Dominio.Entities;

namespace Dominio.Interfaces;

public interface IItemServicoRepository
{
    Task<IEnumerable<ItemServico>> GetByServicoIdAsync(int servicoId);
    Task<ItemServico?> GetByIdAsync(int id);
    Task<ItemServico> AddAsync(ItemServico item);
    Task<ItemServico> UpdateAsync(ItemServico item);
    Task<bool> DeleteAsync(int id);
}
