using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Infra.Data;

namespace Infra.Repositories
{
    public class ServicoRepository : IServicoRepository
    {
        private readonly AppDbContext _context;

        public ServicoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Servico>> GetAllAsync()
        {
            return await _context.Servicos
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<Servico?> GetByIdAsync(int id)
        {
            return await _context.Servicos
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .Include(s => s.ItensServico)
                .Include(s => s.ItensPeca)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Servico>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Servicos
                .Where(s => s.ClienteId == clienteId)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetByVeiculoIdAsync(int veiculoId)
        {
            return await _context.Servicos
                .Where(s => s.VeiculoId == veiculoId)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetByStatusAsync(StatusServico status)
        {
            return await _context.Servicos
                .Where(s => s.Status == status)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _context.Servicos
                .Where(s => s.DataEntrada >= inicio && s.DataEntrada <= fim)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetEmAbertoAsync()
        {
            return await _context.Servicos
                .Where(s => s.Status == StatusServico.Aberto)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetEmAndamentoAsync()
        {
            return await _context.Servicos
                .Where(s => s.Status == StatusServico.EmAndamento || s.Status == StatusServico.AguardandoPeca)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servico>> GetFinalizadosAsync()
        {
            return await _context.Servicos
                .Where(s => s.Status == StatusServico.Finalizado)
                .Include(s => s.Cliente)
                .Include(s => s.Veiculo)
                .Include(s => s.MovimentacoesFinanceiras)
                .OrderByDescending(s => s.DataConclusao)
                .ToListAsync();
        }

        public async Task<Servico> AddAsync(Servico servico)
        {
            _context.Servicos.Add(servico);
            await _context.SaveChangesAsync();
            return servico;
        }

        public async Task<Servico> UpdateAsync(Servico servico)
        {
            _context.Servicos.Update(servico);
            await _context.SaveChangesAsync();
            return servico;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico == null) return false;

            var manutencoes = await _context.ManutencoesPeriodicas
                .Where(m => m.ServicoId == id).ToListAsync();
            foreach (var m in manutencoes) m.ServicoId = null;

            var agendamentos = await _context.Agendamentos
                .Where(a => a.ServicoId == id).ToListAsync();
            foreach (var a in agendamentos) a.ServicoId = null;

            _context.Servicos.Remove(servico);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
