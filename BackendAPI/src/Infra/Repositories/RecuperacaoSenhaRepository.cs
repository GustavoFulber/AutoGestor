using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class RecuperacaoSenhaRepository : IRecuperacaoSenhaRepository
    {
        private readonly AppDbContext _context;

        public RecuperacaoSenhaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RecuperacaoSenha> AddAsync(RecuperacaoSenha recuperacao)
        {
            _context.RecuperacoesSenha.Add(recuperacao);
            await _context.SaveChangesAsync();
            return recuperacao;
        }

        public async Task<RecuperacaoSenha?> GetByTokenHashAsync(string tokenHash)
        {
            return await _context.RecuperacoesSenha
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.TokenHash == tokenHash && !r.Utilizado && r.DataExpiracao > DateTime.UtcNow);
        }

        public async Task InvalidarTokensDoUsuarioAsync(int usuarioId)
        {
            var tokens = await _context.RecuperacoesSenha
                .Where(r => r.UsuarioId == usuarioId && !r.Utilizado)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.Utilizado = true;
                token.DataUtilizacao = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task MarcarComoUtilizadoAsync(int id)
        {
            var recuperacao = await _context.RecuperacoesSenha.FindAsync(id);
            if (recuperacao == null) return;

            recuperacao.Utilizado = true;
            recuperacao.DataUtilizacao = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
