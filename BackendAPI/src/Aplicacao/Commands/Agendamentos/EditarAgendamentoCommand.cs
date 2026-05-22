using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class EditarAgendamentoCommand : IRequest<Agendamento>
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string TipoServico { get; set; } = string.Empty;
    public string DescricaoProblema { get; set; } = string.Empty;
    public DateTime DataDesejada { get; set; }
    public string HorarioDesejado { get; set; } = string.Empty;
    public string HorarioFim { get; set; } = string.Empty;
    public string Observacoes { get; set; } = string.Empty;
    public StatusAgendamento? Status { get; set; }
}

public class EditarAgendamentoCommandHandler : IRequestHandler<EditarAgendamentoCommand, Agendamento>
{
    private readonly IAgendamentoRepository _repo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public EditarAgendamentoCommandHandler(
        IAgendamentoRepository repo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _repo = repo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Agendamento> Handle(EditarAgendamentoCommand request, CancellationToken cancellationToken)
    {
        var agendamento = await _repo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Agendamento {request.Id} não encontrado.");

        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Não é possível editar um agendamento cancelado.");

        if (string.IsNullOrWhiteSpace(request.TipoServico))
            throw new InvalidOperationException("O tipo de serviço é obrigatório.");

        var cpfLimpo = new string(request.Cpf.Where(char.IsDigit).ToArray());
        var placaNormalizada = request.Placa.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        if (!string.IsNullOrWhiteSpace(cpfLimpo))
        {
            var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
            if (cliente != null) agendamento.ClienteId = cliente.Id;
        }

        if (!string.IsNullOrWhiteSpace(placaNormalizada))
        {
            var veiculo = await _veiculoRepo.GetByPlacaAsync(placaNormalizada);
            if (veiculo != null) agendamento.VeiculoId = veiculo.Id;
        }

        agendamento.Nome = request.Nome;
        agendamento.Cpf = cpfLimpo;
        agendamento.Telefone = request.Telefone;
        agendamento.WhatsApp = !string.IsNullOrWhiteSpace(request.WhatsApp) ? request.WhatsApp : request.Telefone;
        agendamento.Placa = placaNormalizada;
        agendamento.Marca = request.Marca;
        agendamento.Modelo = request.Modelo;
        agendamento.TipoServico = request.TipoServico;
        agendamento.DescricaoProblema = request.DescricaoProblema;
        agendamento.DataDesejada = request.DataDesejada;
        agendamento.HorarioDesejado = request.HorarioDesejado;
        agendamento.HorarioFim = request.HorarioFim;
        agendamento.Observacoes = request.Observacoes;

        if (request.Status.HasValue)
            agendamento.Status = request.Status.Value;

        agendamento.UpdatedAt = DateTime.UtcNow;

        return await _repo.UpdateAsync(agendamento);
    }
}
