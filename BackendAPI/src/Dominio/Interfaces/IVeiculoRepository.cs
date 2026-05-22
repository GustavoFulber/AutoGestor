using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IVeiculoRepository
    {
        Task<IEnumerable<Veiculo>> GetAllAsync();
        Task<IEnumerable<Veiculo>> GetActiveAsync();
        Task<Veiculo?> GetByIdAsync(int id);
        Task<Veiculo?> GetByPlacaAsync(string placa);
        Task<IEnumerable<Veiculo>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<Veiculo>> SearchByPlacaAsync(string placa);
        Task<Veiculo> AddAsync(Veiculo veiculo);
        Task<Veiculo> UpdateAsync(Veiculo veiculo);
        Task<bool> DeleteAsync(int id);
        Task<bool> DesativarAsync(int id);
    }
}
