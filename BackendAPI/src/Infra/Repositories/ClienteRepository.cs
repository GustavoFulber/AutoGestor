using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;
using Infra.Data;

namespace Infra.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            return await _context.Clientes
                .Include(c => c.Veiculos)
                .Include(c => c.Servicos)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cliente>> GetActiveAsync()
        {
            return await _context.Clientes
                .Where(c => c.Ativo)
                .Include(c => c.Veiculos)
                .Include(c => c.Servicos)
                .ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes
                .Include(c => c.Veiculos)
                .Include(c => c.Servicos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cliente?> GetByCpfCnpjAsync(string cpfCnpj)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.CpfCnpj == cpfCnpj);
        }

        public async Task<IEnumerable<Cliente>> SearchByNameAsync(string nome)
        {
            return await _context.Clientes
                .Where(c => c.Nome.Contains(nome))
                .Include(c => c.Veiculos)
                .Include(c => c.Servicos)
                .ToListAsync();
        }

        public async Task<Cliente> AddAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return false;

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DesativarAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return false;

            cliente.Ativo = false;
            cliente.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
