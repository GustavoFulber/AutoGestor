using Dominio.Entities;
using Dominio.DTOs;

namespace Dominio.Interfaces
{
    public interface IMovimentacaoFinanceiraRepository
    {
        Task<IEnumerable<MovimentacaoFinanceira>> GetAllAsync();
        Task<MovimentacaoFinanceira?> GetByIdAsync(int id);
        Task<IEnumerable<MovimentacaoFinanceira>> GetByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<IEnumerable<MovimentacaoFinanceira>> GetByTipoAsync(TipoMovimentacao tipo);
        Task<IEnumerable<MovimentacaoFinanceira>> GetByCategoriaAsync(CategoriaMovimentacao categoria);
        Task<IEnumerable<MovimentacaoFinanceira>> GetByServicoIdAsync(int servicoId);
        Task<decimal> GetTotalEntradasAsync(DateTime inicio, DateTime fim);
        Task<decimal> GetTotalSaidasAsync(DateTime inicio, DateTime fim);
        Task<decimal> GetSaldoAsync(DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<ResumoMensalDto[]> GetResumoMensalAsync(int ano);
        Task<MovimentacaoFinanceira> AddAsync(MovimentacaoFinanceira movimentacao);
        Task<MovimentacaoFinanceira> UpdateAsync(MovimentacaoFinanceira movimentacao);
        Task<bool> DeleteAsync(int id);
    }
}
