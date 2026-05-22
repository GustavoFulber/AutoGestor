using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class ItemPecaRepository : IItemPecaRepository
{
    private readonly AppDbContext _context;

    public ItemPecaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItemPeca>> GetByServicoIdAsync(int servicoId) =>
        await _context.ItensPeca.Where(i => i.ServicoId == servicoId).ToListAsync();

    public async Task<ItemPeca?> GetByIdAsync(int id) =>
        await _context.ItensPeca.FirstOrDefaultAsync(i => i.Id == id);

    public async Task<ItemPeca> AddAsync(ItemPeca item)
    {
        _context.ItensPeca.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<ItemPeca> UpdateAsync(ItemPeca item)
    {
        _context.ItensPeca.Update(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.ItensPeca.FindAsync(id);
        if (item == null) return false;
        _context.ItensPeca.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}
