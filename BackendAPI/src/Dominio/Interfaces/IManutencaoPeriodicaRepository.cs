using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IManutencaoPeriodicaRepository
    {
        Task<IEnumerable<ManutencaoPeriodica>> GetAllAsync();
        Task<ManutencaoPeriodica?> GetByIdAsync(int id);
        Task<IEnumerable<ManutencaoPeriodica>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<ManutencaoPeriodica>> GetByVeiculoIdAsync(int veiculoId);
        Task<IEnumerable<ManutencaoPeriodica>> GetProximasVencimentoAsync(int dias);
        Task<IEnumerable<ManutencaoPeriodica>> GetVencidasAsync();
        Task<IEnumerable<ManutencaoPeriodica>> GetByStatusAsync(StatusManutencao status);
        Task<ManutencaoPeriodica> AddAsync(ManutencaoPeriodica manutencao);
        Task<ManutencaoPeriodica> UpdateAsync(ManutencaoPeriodica manutencao);
        Task<bool> DeleteAsync(int id);
        Task<bool> AtualizarStatusAsync(int id, StatusManutencao status);
        Task<IEnumerable<ManutencaoPeriodica>> GetVencendoAsync(int dias);
    }
}
