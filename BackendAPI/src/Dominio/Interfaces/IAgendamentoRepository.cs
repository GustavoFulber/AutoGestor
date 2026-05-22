using Dominio.Entities;

namespace Dominio.Interfaces;

public interface IAgendamentoRepository
{
    Task<IEnumerable<Agendamento>> GetAllAsync();
    Task<IEnumerable<Agendamento>> GetByStatusAsync(StatusAgendamento status);
    Task<IEnumerable<Agendamento>> GetByDataAsync(DateTime data);
    Task<IEnumerable<Agendamento>> GetByFiltrosAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        StatusAgendamento? status,
        string? clienteNome,
        string? placa,
        string? tipoServico);
    Task<Agendamento?> GetByIdAsync(int id);
    Task<Agendamento> AddAsync(Agendamento agendamento);
    Task<Agendamento> UpdateAsync(Agendamento agendamento);
    Task<bool> DeleteAsync(int id);
}
