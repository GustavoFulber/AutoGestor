using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Infra.Data;

namespace Infra.Repositories
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly AppDbContext _context;

        public VeiculoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Veiculo>> GetAllAsync()
        {
            return await _context.Veiculos
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .ToListAsync();
        }

        public async Task<IEnumerable<Veiculo>> GetActiveAsync()
        {
            return await _context.Veiculos
                .Where(v => v.Ativo)
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .ToListAsync();
        }

        public async Task<Veiculo?> GetByIdAsync(int id)
        {
            return await _context.Veiculos
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Veiculo?> GetByPlacaAsync(string placa)
        {
            return await _context.Veiculos
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .FirstOrDefaultAsync(v => v.Placa == placa);
        }

        public async Task<IEnumerable<Veiculo>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Veiculos
                .Where(v => v.ClienteId == clienteId)
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .ToListAsync();
        }

        public async Task<IEnumerable<Veiculo>> SearchByPlacaAsync(string placa)
        {
            return await _context.Veiculos
                .Where(v => v.Placa.Contains(placa))
                .Include(v => v.Cliente)
                .Include(v => v.Servicos)
                .Include(v => v.Manutencoes)
                .ToListAsync();
        }

        public async Task<Veiculo> AddAsync(Veiculo veiculo)
        {
            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();
            return veiculo;
        }

        public async Task<Veiculo> UpdateAsync(Veiculo veiculo)
        {
            _context.Veiculos.Update(veiculo);
            await _context.SaveChangesAsync();
            return veiculo;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null) return false;

            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DesativarAsync(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null) return false;

            veiculo.Ativo = false;
            veiculo.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
