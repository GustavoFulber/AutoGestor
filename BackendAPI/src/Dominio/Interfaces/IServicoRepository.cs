using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IServicoRepository
    {
        Task<IEnumerable<Servico>> GetAllAsync();
        Task<Servico?> GetByIdAsync(int id);
        Task<IEnumerable<Servico>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<Servico>> GetByVeiculoIdAsync(int veiculoId);
        Task<IEnumerable<Servico>> GetByStatusAsync(StatusServico status);
        Task<IEnumerable<Servico>> GetByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<IEnumerable<Servico>> GetEmAbertoAsync();
        Task<IEnumerable<Servico>> GetEmAndamentoAsync();
        Task<IEnumerable<Servico>> GetFinalizadosAsync();
        Task<Servico> AddAsync(Servico servico);
        Task<Servico> UpdateAsync(Servico servico);
        Task<bool> DeleteAsync(int id);
    }
}
