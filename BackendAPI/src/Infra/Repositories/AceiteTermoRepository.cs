using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class AceiteTermoRepository : IAceiteTermoRepository
    {
        private readonly AppDbContext _context;

        public AceiteTermoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AceiteTermo?> ObterUltimoAceitePorUsuarioAsync(int usuarioId)
        {
            return await _context.AceitesTermos
                .Where(a => a.UsuarioId == usuarioId)
                .OrderByDescending(a => a.DataAceite)
                .FirstOrDefaultAsync();
        }

        public async Task<AceiteTermo> RegistrarAceiteAsync(AceiteTermo aceite)
        {
            _context.AceitesTermos.Add(aceite);
            await _context.SaveChangesAsync();
            return aceite;
        }
    }
}
