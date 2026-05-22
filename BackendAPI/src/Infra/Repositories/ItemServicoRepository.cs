using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class ItemServicoRepository : IItemServicoRepository
{
    private readonly AppDbContext _context;

    public ItemServicoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItemServico>> GetByServicoIdAsync(int servicoId) =>
        await _context.ItensServico.Where(i => i.ServicoId == servicoId).ToListAsync();

    public async Task<ItemServico?> GetByIdAsync(int id) =>
        await _context.ItensServico.FirstOrDefaultAsync(i => i.Id == id);

    public async Task<ItemServico> AddAsync(ItemServico item)
    {
        _context.ItensServico.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<ItemServico> UpdateAsync(ItemServico item)
    {
        _context.ItensServico.Update(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.ItensServico.FindAsync(id);
        if (item == null) return false;
        _context.ItensServico.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
