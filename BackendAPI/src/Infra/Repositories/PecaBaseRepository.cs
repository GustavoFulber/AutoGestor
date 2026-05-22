using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class PecaBaseRepository : IPecaBaseRepository
    {
        private readonly AppDbContext _context;

        public PecaBaseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PecaBase>> GetAllAsync(string busca = "")
        {
            var query = _context.PecasBase.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busca))
                query = query.Where(p => p.Nome.Contains(busca) || p.Referencia.Contains(busca) || p.Categoria.Contains(busca));
            return await query.OrderBy(p => p.Nome).ToListAsync();
        }

        public async Task<PecaBase?> GetByIdAsync(int id)
        {
            return await _context.PecasBase.FindAsync(id);
        }

        public async Task<IEnumerable<PecaBase>> SearchAsync(string busca, int limite = 10)
        {
            return await _context.PecasBase
                .Where(p => p.Nome.Contains(busca) || p.Referencia.Contains(busca))
                .OrderBy(p => p.Nome)
                .Take(limite)
                .ToListAsync();
        }

        public async Task<PecaBase?> GetByNomeExatoAsync(string nome)
        {
            return await _context.PecasBase
                .FirstOrDefaultAsync(p => p.Nome.ToLower() == nome.ToLower());
        }

        public async Task<PecaBase> AddAsync(PecaBase peca)
        {
            _context.PecasBase.Add(peca);
            await _context.SaveChangesAsync();
            return peca;
        }

        public async Task<PecaBase> UpdateAsync(PecaBase peca)
        {
            peca.UpdatedAt = DateTime.UtcNow;
            _context.PecasBase.Update(peca);
            await _context.SaveChangesAsync();
            return peca;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var peca = await _context.PecasBase.FindAsync(id);
            if (peca == null) return false;
            _context.PecasBase.Remove(peca);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
