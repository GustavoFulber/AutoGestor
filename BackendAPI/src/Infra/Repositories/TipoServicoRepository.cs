using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class TipoServicoRepository : ITipoServicoRepository
    {
        private readonly AppDbContext _context;

        public TipoServicoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TipoServico>> GetAllAsync(string busca = "")
        {
            var query = _context.TiposServico.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                query = query.Where(t => t.Nome.Contains(busca) || t.Categoria.Contains(busca));
            return await query.OrderBy(t => t.Nome).ToListAsync();
        }

        public async Task<TipoServico?> GetByIdAsync(int id)
        {
            return await _context.TiposServico.FindAsync(id);
        }

        public async Task<IEnumerable<TipoServico>> SearchAsync(string busca, int limite = 10)
        {
            return await _context.TiposServico
                .Where(t => t.Nome.Contains(busca))
                .OrderBy(t => t.Nome)
                .Take(limite)
                .ToListAsync();
        }

        public async Task<TipoServico?> GetByNomeExatoAsync(string nome)
        {
            return await _context.TiposServico
                .FirstOrDefaultAsync(t => t.Nome.ToLower() == nome.ToLower());
        }

        public async Task<TipoServico> AddAsync(TipoServico tipo)
        {
            _context.TiposServico.Add(tipo);
            await _context.SaveChangesAsync();
            return tipo;
        }

        public async Task<TipoServico> UpdateAsync(TipoServico tipo)
        {
            tipo.UpdatedAt = DateTime.UtcNow;
            _context.TiposServico.Update(tipo);
            await _context.SaveChangesAsync();
            return tipo;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tipo = await _context.TiposServico.FindAsync(id);
            if (tipo == null) return false;
            _context.TiposServico.Remove(tipo);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
