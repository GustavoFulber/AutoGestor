using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Agendamentos;

public class CreateOSFromAgendamentoCommand : IRequest<Servico>
{
    public int AgendamentoId { get; set; }
}

public class CreateOSFromAgendamentoCommandHandler : IRequestHandler<CreateOSFromAgendamentoCommand, Servico>
{
    private readonly IAgendamentoRepository _agendamentoRepo;
    private readonly IServicoRepository _servicoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public CreateOSFromAgendamentoCommandHandler(
        IAgendamentoRepository agendamentoRepo,
        IServicoRepository servicoRepo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _agendamentoRepo = agendamentoRepo;
        _servicoRepo = servicoRepo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Servico> Handle(CreateOSFromAgendamentoCommand request, CancellationToken cancellationToken)
    {
        var agendamento = await _agendamentoRepo.GetByIdAsync(request.AgendamentoId)
            ?? throw new KeyNotFoundException("Agendamento não encontrado.");
        if (agendamento.ServicoId.HasValue)
            throw new InvalidOperationException("Já existe uma OS vinculada a este agendamento.");
        if (agendamento.Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException("Não é possível criar OS para um agendamento cancelado.");

        int clienteId;
        int veiculoId;

        if (agendamento.ClienteId.HasValue)
        {
            clienteId = agendamento.ClienteId.Value;
        }
        else
        {
            var novoCliente = new Cliente
            {
                Nome = agendamento.Nome,
                Telefone = agendamento.Telefone,
                WhatsApp = agendamento.WhatsApp,
                CpfCnpj = agendamento.Cpf
            };
            novoCliente = await _clienteRepo.AddAsync(novoCliente);
            clienteId = novoCliente.Id;
            agendamento.ClienteId = clienteId;
        }

        if (agendamento.VeiculoId.HasValue)
        {
            veiculoId = agendamento.VeiculoId.Value;
        }
        else
        {
            var novoVeiculo = new Veiculo
            {
                ClienteId = clienteId,
                Placa = agendamento.Placa,
                Marca = agendamento.Marca,
                Modelo = agendamento.Modelo,
                Ano = DateTime.Now.Year
            };
            novoVeiculo = await _veiculoRepo.AddAsync(novoVeiculo);
            veiculoId = novoVeiculo.Id;
            agendamento.VeiculoId = veiculoId;
        }

        var servico = new Servico
        {
            ClienteId = clienteId,
            VeiculoId = veiculoId,
            DataEntrada = DateTime.UtcNow,
            DescricaoProblema = !string.IsNullOrWhiteSpace(agendamento.DescricaoProblema)
                ? agendamento.DescricaoProblema
                : agendamento.TipoServico,
            Observacoes = $"Criado a partir do agendamento #{agendamento.Id}. {agendamento.Observacoes}".Trim(),
            Status = StatusServico.Aberto
        };

        servico = await _servicoRepo.AddAsync(servico);

        agendamento.ServicoId = servico.Id;
        agendamento.Status = StatusAgendamento.Concluido;
        agendamento.UpdatedAt = DateTime.UtcNow;
        await _agendamentoRepo.UpdateAsync(agendamento);

        return servico;
    }
}
