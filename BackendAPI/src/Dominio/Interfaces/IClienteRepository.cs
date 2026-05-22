using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Cliente>> GetAllAsync();
        Task<IEnumerable<Cliente>> GetActiveAsync();
        Task<Cliente?> GetByIdAsync(int id);
        Task<Cliente?> GetByCpfCnpjAsync(string cpfCnpj);
        Task<IEnumerable<Cliente>> SearchByNameAsync(string nome);
        Task<Cliente> AddAsync(Cliente cliente);
        Task<Cliente> UpdateAsync(Cliente cliente);
        Task<bool> DeleteAsync(int id);
        Task<bool> DesativarAsync(int id);
    }
}
