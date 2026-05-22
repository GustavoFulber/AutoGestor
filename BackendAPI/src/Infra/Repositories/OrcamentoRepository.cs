using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class OrcamentoRepository : IOrcamentoRepository
    {
        private readonly AppDbContext _context;

        public OrcamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Orcamento>> GetAllAsync(bool incluirArquivados = false)
        {
            return await _context.Orcamentos
                .Where(o => incluirArquivados || !o.Arquivado)
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.ItensServico)
                .Include(o => o.ItensPeca)
                .OrderByDescending(o => o.DataCriacao)
                .ToListAsync();
        }

        public async Task<Orcamento?> GetByIdAsync(int id)
        {
            return await _context.Orcamentos
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.ItensServico)
                .Include(o => o.ItensPeca)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Orcamento>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Orcamentos
                .Where(o => o.ClienteId == clienteId && !o.Arquivado)
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.ItensServico)
                .Include(o => o.ItensPeca)
                .OrderByDescending(o => o.DataCriacao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Orcamento>> GetByStatusAsync(StatusOrcamento status)
        {
            return await _context.Orcamentos
                .Where(o => o.Status == status && !o.Arquivado)
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.ItensServico)
                .Include(o => o.ItensPeca)
                .OrderByDescending(o => o.DataCriacao)
                .ToListAsync();
        }

        public async Task<Orcamento> AddAsync(Orcamento orcamento)
        {
            _context.Orcamentos.Add(orcamento);
            await _context.SaveChangesAsync();
            return orcamento;
        }

        public async Task<Orcamento> UpdateAsync(Orcamento orcamento)
        {
            _context.Orcamentos.Update(orcamento);
            await _context.SaveChangesAsync();
            return orcamento;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var orcamento = await _context.Orcamentos.FindAsync(id);
            if (orcamento == null) return false;
            _context.Orcamentos.Remove(orcamento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ItemServicoOrcamento> AddItemServicoAsync(ItemServicoOrcamento item)
        {
            _context.ItensServicoOrcamento.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<ItemServicoOrcamento> UpdateItemServicoAsync(ItemServicoOrcamento item)
        {
            _context.ItensServicoOrcamento.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> DeleteItemServicoAsync(int itemId)
        {
            var item = await _context.ItensServicoOrcamento.FindAsync(itemId);
            if (item == null) return false;
            _context.ItensServicoOrcamento.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ItemPecaOrcamento> AddItemPecaAsync(ItemPecaOrcamento item)
        {
            _context.ItensPecaOrcamento.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<ItemPecaOrcamento> UpdateItemPecaAsync(ItemPecaOrcamento item)
        {
            _context.ItensPecaOrcamento.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> DeleteItemPecaAsync(int itemId)
        {
            var item = await _context.ItensPecaOrcamento.FindAsync(itemId);
            if (item == null) return false;
            _context.ItensPecaOrcamento.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
