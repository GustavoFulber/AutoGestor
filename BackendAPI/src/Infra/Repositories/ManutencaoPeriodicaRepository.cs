using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Infra.Data;

namespace Infra.Repositories
{
    public class ManutencaoPeriodicaRepository : IManutencaoPeriodicaRepository
    {
        private readonly AppDbContext _context;

        public ManutencaoPeriodicaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetAllAsync()
        {
            return await _context.ManutencoesPeriodicas
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<ManutencaoPeriodica?> GetByIdAsync(int id)
        {
            return await _context.ManutencoesPeriodicas
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.ManutencoesPeriodicas
                .Where(m => m.ClienteId == clienteId)
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetByVeiculoIdAsync(int veiculoId)
        {
            return await _context.ManutencoesPeriodicas
                .Where(m => m.VeiculoId == veiculoId)
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetProximasVencimentoAsync(int dias)
        {
            var dataLimite = DateTime.Now.AddDays(dias);
            return await _context.ManutencoesPeriodicas
                .Where(m => m.DataPrevistaProximaManutencao <= dataLimite && 
                           m.DataPrevistaProximaManutencao > DateTime.Now &&
                           m.Status == StatusManutencao.EmDia)
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetVencidasAsync()
        {
            return await _context.ManutencoesPeriodicas
                .Where(m => m.DataPrevistaProximaManutencao < DateTime.Now && 
                           m.Status != StatusManutencao.Realizada && 
                           m.Status != StatusManutencao.Cancelada)
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetByStatusAsync(StatusManutencao status)
        {
            return await _context.ManutencoesPeriodicas
                .Where(m => m.Status == status)
                .Include(m => m.Cliente)
                .Include(m => m.Veiculo)
                .Include(m => m.Servico)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<ManutencaoPeriodica> AddAsync(ManutencaoPeriodica manutencao)
        {
            _context.ManutencoesPeriodicas.Add(manutencao);
            await _context.SaveChangesAsync();
            return manutencao;
        }

        public async Task<ManutencaoPeriodica> UpdateAsync(ManutencaoPeriodica manutencao)
        {
            _context.ManutencoesPeriodicas.Update(manutencao);
            await _context.SaveChangesAsync();
            return manutencao;
        }

        public async Task<bool> AtualizarStatusAsync(int id, StatusManutencao status)
        {
            var manutencao = await _context.ManutencoesPeriodicas.FindAsync(id);
            if (manutencao == null) return false;

            manutencao.Status = status;
            manutencao.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ManutencaoPeriodica>> GetVencendoAsync(int dias)
        {
            var dataLimite = DateTime.Today.AddDays(dias);
            var hoje = DateTime.Today;
            
            return await _context.ManutencoesPeriodicas
                .Where(m => m.DataPrevistaProximaManutencao >= hoje && 
                           m.DataPrevistaProximaManutencao <= dataLimite &&
                           m.Status != StatusManutencao.Realizada &&
                           m.Status != StatusManutencao.Cancelada)
                .OrderBy(m => m.DataPrevistaProximaManutencao)
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var manutencao = await _context.ManutencoesPeriodicas.FindAsync(id);
            if (manutencao == null)
                return false;

            _context.ManutencoesPeriodicas.Remove(manutencao);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
