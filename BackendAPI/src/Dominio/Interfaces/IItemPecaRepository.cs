using Dominio.Entities;

namespace Dominio.Interfaces;

public interface IItemPecaRepository
{
    Task<IEnumerable<ItemPeca>> GetByServicoIdAsync(int servicoId);
    Task<ItemPeca?> GetByIdAsync(int id);
    Task<ItemPeca> AddAsync(ItemPeca item);
    Task<ItemPeca> UpdateAsync(ItemPeca item);
    Task<bool> DeleteAsync(int id);
}
