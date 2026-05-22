using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class SolicitacaoLgpdRepository : ISolicitacaoLgpdRepository
    {
        private readonly AppDbContext _context;

        public SolicitacaoLgpdRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SolicitacaoLgpd> CriarAsync(SolicitacaoLgpd solicitacao)
        {
            _context.SolicitacoesLgpd.Add(solicitacao);
            await _context.SaveChangesAsync();
            return solicitacao;
        }

        public async Task<IEnumerable<SolicitacaoLgpd>> ListarTodasAsync()
        {
            return await _context.SolicitacoesLgpd
                .Include(s => s.Usuario)
                .OrderByDescending(s => s.CriadoEm)
                .ToListAsync();
        }

        public async Task<IEnumerable<SolicitacaoLgpd>> ListarPorUsuarioAsync(int usuarioId)
        {
            return await _context.SolicitacoesLgpd
                .Where(s => s.UsuarioId == usuarioId)
                .OrderByDescending(s => s.CriadoEm)
                .ToListAsync();
        }

        public async Task<SolicitacaoLgpd?> ObterPorIdAsync(int id)
        {
            return await _context.SolicitacoesLgpd
                .Include(s => s.Usuario)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SolicitacaoLgpd> AtualizarAsync(SolicitacaoLgpd solicitacao)
        {
            _context.SolicitacoesLgpd.Update(solicitacao);
            await _context.SaveChangesAsync();
            return solicitacao;
        }
    }
}
