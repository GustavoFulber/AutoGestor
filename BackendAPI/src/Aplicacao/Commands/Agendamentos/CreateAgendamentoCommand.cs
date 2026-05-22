using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class CreateAgendamentoCommand : IRequest<Agendamento>
{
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
    public bool CriadoInternamente { get; set; } = false;
}

public class CreateAgendamentoCommandHandler : IRequestHandler<CreateAgendamentoCommand, Agendamento>
{
    private readonly IAgendamentoRepository _agendamentoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public CreateAgendamentoCommandHandler(
        IAgendamentoRepository agendamentoRepo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _agendamentoRepo = agendamentoRepo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Agendamento> Handle(CreateAgendamentoCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new InvalidOperationException("O nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(request.Cpf))
            throw new InvalidOperationException("O CPF é obrigatório.");
        if (string.IsNullOrWhiteSpace(request.TipoServico))
            throw new InvalidOperationException("O tipo de serviço é obrigatório.");
        if (request.DataDesejada < DateTime.Today)
            throw new InvalidOperationException("A data desejada não pode ser no passado.");

        var cpfLimpo = new string(request.Cpf.Where(char.IsDigit).ToArray());
        var placaNormalizada = request.Placa.Replace("-", "").Replace(" ", "").ToUpperInvariant();

        int? clienteId = null;
        int? veiculoId = null;

        if (!string.IsNullOrWhiteSpace(cpfLimpo))
        {
            var cliente = await _clienteRepo.GetByCpfCnpjAsync(cpfLimpo);
            clienteId = cliente?.Id;
        }

        if (!string.IsNullOrWhiteSpace(placaNormalizada))
        {
            var veiculo = await _veiculoRepo.GetByPlacaAsync(placaNormalizada);
            veiculoId = veiculo?.Id;
        }

        var agendamento = new Agendamento
        {
            ClienteId = clienteId,
            VeiculoId = veiculoId,
            Nome = request.Nome,
            Cpf = cpfLimpo,
            Telefone = request.Telefone,
            WhatsApp = !string.IsNullOrWhiteSpace(request.WhatsApp) ? request.WhatsApp : request.Telefone,
            Placa = placaNormalizada,
            Marca = request.Marca,
            Modelo = request.Modelo,
            TipoServico = request.TipoServico,
            DescricaoProblema = request.DescricaoProblema,
            DataDesejada = request.DataDesejada,
            HorarioDesejado = request.HorarioDesejado,
            HorarioFim = request.HorarioFim,
            Observacoes = request.Observacoes,
            Status = request.CriadoInternamente ? StatusAgendamento.Agendado : StatusAgendamento.Solicitado
        };

        return await _agendamentoRepo.AddAsync(agendamento);
    }
}
