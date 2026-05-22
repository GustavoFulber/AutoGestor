using Dominio.Entities;
using Dominio.Interfaces;
using Dominio.DTOs;
using Microsoft.EntityFrameworkCore;
using Infra.Data;

namespace Infra.Repositories
{
    public class MovimentacaoFinanceiraRepository : IMovimentacaoFinanceiraRepository
    {
        private readonly AppDbContext _context;

        public MovimentacaoFinanceiraRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MovimentacaoFinanceira>> GetAllAsync()
        {
            return await _context.MovimentacoesFinanceiras
                .Include(m => m.Servico)
                .OrderByDescending(m => m.Data)
                .ToListAsync();
        }

        public async Task<MovimentacaoFinanceira?> GetByIdAsync(int id)
        {
            return await _context.MovimentacoesFinanceiras
                .Include(m => m.Servico)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<MovimentacaoFinanceira>> GetByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.Data >= inicio && m.Data <= fim)
                .Include(m => m.Servico)
                .OrderByDescending(m => m.Data)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacaoFinanceira>> GetByTipoAsync(TipoMovimentacao tipo)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.Tipo == tipo)
                .Include(m => m.Servico)
                .OrderByDescending(m => m.Data)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacaoFinanceira>> GetByCategoriaAsync(CategoriaMovimentacao categoria)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.Categoria == categoria)
                .Include(m => m.Servico)
                .OrderByDescending(m => m.Data)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacaoFinanceira>> GetByServicoIdAsync(int servicoId)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.ServicoId == servicoId)
                .Include(m => m.Servico)
                .OrderByDescending(m => m.Data)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalEntradasAsync(DateTime inicio, DateTime fim)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.Tipo == TipoMovimentacao.Entrada && m.Data >= inicio && m.Data <= fim)
                .SumAsync(m => m.Valor);
        }

        public async Task<decimal> GetTotalSaidasAsync(DateTime inicio, DateTime fim)
        {
            return await _context.MovimentacoesFinanceiras
                .Where(m => m.Tipo == TipoMovimentacao.Saida && m.Data >= inicio && m.Data <= fim)
                .SumAsync(m => m.Valor);
        }

        public async Task<decimal> GetSaldoAsync(DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var inicio = dataInicio ?? DateTime.MinValue;
            var fim = dataFim ?? DateTime.MaxValue;
            
            var entradas = await GetTotalEntradasAsync(inicio, fim);
            var saidas = await GetTotalSaidasAsync(inicio, fim);
            
            return entradas - saidas;
        }

        public async Task<ResumoMensalDto[]> GetResumoMensalAsync(int ano)
        {
            var movimentacoes = await _context.MovimentacoesFinanceiras
                .Where(m => m.Data.Year == ano)
                .GroupBy(m => new { m.Data.Month, m.Data.Year })
                .Select(g => new ResumoMensalDto
                {
                    Mes = g.Key.Month,
                    Ano = g.Key.Year,
                    TotalEntradas = g.Where(m => m.Tipo == TipoMovimentacao.Entrada).Sum(m => m.Valor),
                    TotalSaidas = g.Where(m => m.Tipo == TipoMovimentacao.Saida).Sum(m => m.Valor),
                    Saldo = g.Where(m => m.Tipo == TipoMovimentacao.Entrada).Sum(m => m.Valor) - 
                           g.Where(m => m.Tipo == TipoMovimentacao.Saida).Sum(m => m.Valor)
                })
                .OrderBy(r => r.Mes)
                .ToArrayAsync();

            return movimentacoes;
        }

        public async Task<MovimentacaoFinanceira> AddAsync(MovimentacaoFinanceira movimentacao)
        {
            _context.MovimentacoesFinanceiras.Add(movimentacao);
            await _context.SaveChangesAsync();
            return movimentacao;
        }

        public async Task<MovimentacaoFinanceira> UpdateAsync(MovimentacaoFinanceira movimentacao)
        {
            _context.MovimentacoesFinanceiras.Update(movimentacao);
            await _context.SaveChangesAsync();
            return movimentacao;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movimentacao = await _context.MovimentacoesFinanceiras.FindAsync(id);
            if (movimentacao == null) return false;

            _context.MovimentacoesFinanceiras.Remove(movimentacao);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
