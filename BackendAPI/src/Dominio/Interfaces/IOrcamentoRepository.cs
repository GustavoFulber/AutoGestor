using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IOrcamentoRepository
    {
        Task<IEnumerable<Orcamento>> GetAllAsync(bool incluirArquivados = false);
        Task<Orcamento?> GetByIdAsync(int id);
        Task<IEnumerable<Orcamento>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<Orcamento>> GetByStatusAsync(StatusOrcamento status);
        Task<Orcamento> AddAsync(Orcamento orcamento);
        Task<Orcamento> UpdateAsync(Orcamento orcamento);
        Task<bool> DeleteAsync(int id);
        Task<ItemServicoOrcamento> AddItemServicoAsync(ItemServicoOrcamento item);
        Task<ItemServicoOrcamento> UpdateItemServicoAsync(ItemServicoOrcamento item);
        Task<bool> DeleteItemServicoAsync(int itemId);
        Task<ItemPecaOrcamento> AddItemPecaAsync(ItemPecaOrcamento item);
        Task<ItemPecaOrcamento> UpdateItemPecaAsync(ItemPecaOrcamento item);
        Task<bool> DeleteItemPecaAsync(int itemId);
    }
}
