using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly AppDbContext _context;

    public AgendamentoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Agendamento>> GetAllAsync() =>
        await _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Veiculo)
            .OrderByDescending(a => a.DataDesejada)
            .ToListAsync();

    public async Task<IEnumerable<Agendamento>> GetByStatusAsync(StatusAgendamento status) =>
        await _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Veiculo)
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.DataDesejada)
            .ToListAsync();

    public async Task<IEnumerable<Agendamento>> GetByDataAsync(DateTime data) =>
        await _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Veiculo)
            .Where(a => a.DataDesejada.Date == data.Date)
            .OrderBy(a => a.HorarioDesejado)
            .ToListAsync();

    public async Task<IEnumerable<Agendamento>> GetByFiltrosAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        StatusAgendamento? status,
        string? clienteNome,
        string? placa,
        string? tipoServico)
    {
        var query = _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Veiculo)
            .AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(a => a.DataDesejada.Date >= dataInicio.Value.Date);
        if (dataFim.HasValue)
            query = query.Where(a => a.DataDesejada.Date <= dataFim.Value.Date);
        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(clienteNome))
            query = query.Where(a => a.Nome.Contains(clienteNome) ||
                (a.Cliente != null && a.Cliente.Nome.Contains(clienteNome)));
        if (!string.IsNullOrWhiteSpace(placa))
            query = query.Where(a => a.Placa.Contains(placa.ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(tipoServico))
            query = query.Where(a => a.TipoServico.Contains(tipoServico));

        return await query
            .OrderBy(a => a.DataDesejada)
            .ThenBy(a => a.HorarioDesejado)
            .ToListAsync();
    }

    public async Task<Agendamento?> GetByIdAsync(int id) =>
        await _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Veiculo)
            .Include(a => a.Servico)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Agendamento> AddAsync(Agendamento agendamento)
    {
        _context.Agendamentos.Add(agendamento);
        await _context.SaveChangesAsync();
        return agendamento;
    }

    public async Task<Agendamento> UpdateAsync(Agendamento agendamento)
    {
        _context.Agendamentos.Update(agendamento);
        await _context.SaveChangesAsync();
        return agendamento;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var agendamento = await _context.Agendamentos.FindAsync(id);
        if (agendamento == null) return false;
        _context.Agendamentos.Remove(agendamento);
        await _context.SaveChangesAsync();
        return true;
    }
}
