using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class CreateOrcamentoCommand : IRequest<Orcamento>
{
    public int? ClienteId { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCnpjCliente { get; set; } = string.Empty;
    public string TelefoneCliente { get; set; } = string.Empty;
    public int? VeiculoId { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string MarcaVeiculo { get; set; } = string.Empty;
    public string ModeloVeiculo { get; set; } = string.Empty;
    public int? AnoVeiculo { get; set; }
    public DateTime? DataValidade { get; set; }
    public string FormasPagamento { get; set; } = string.Empty;
    public string ObservacaoCliente { get; set; } = string.Empty;
    public string ObservacaoInterna { get; set; } = string.Empty;
    public decimal Desconto { get; set; }
}

public class CreateOrcamentoCommandHandler : IRequestHandler<CreateOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public CreateOrcamentoCommandHandler(
        IOrcamentoRepository orcamentoRepo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Orcamento> Handle(CreateOrcamentoCommand request, CancellationToken cancellationToken)
    {
        if (request.ClienteId.HasValue)
        {
            var cliente = await _clienteRepo.GetByIdAsync(request.ClienteId.Value)
                ?? throw new KeyNotFoundException("Cliente não encontrado.");

            request.NomeCliente = string.IsNullOrWhiteSpace(request.NomeCliente) ? cliente.Nome : request.NomeCliente;
            request.CpfCnpjCliente = string.IsNullOrWhiteSpace(request.CpfCnpjCliente) ? cliente.CpfCnpj : request.CpfCnpjCliente;
            request.TelefoneCliente = string.IsNullOrWhiteSpace(request.TelefoneCliente) ? (cliente.WhatsApp ?? cliente.Telefone) : request.TelefoneCliente;
        }

        if (request.VeiculoId.HasValue)
        {
            var veiculo = await _veiculoRepo.GetByIdAsync(request.VeiculoId.Value)
                ?? throw new KeyNotFoundException("Veículo não encontrado.");

            request.Placa = string.IsNullOrWhiteSpace(request.Placa) ? veiculo.Placa : request.Placa;
            request.MarcaVeiculo = string.IsNullOrWhiteSpace(request.MarcaVeiculo) ? veiculo.Marca : request.MarcaVeiculo;
            request.ModeloVeiculo = string.IsNullOrWhiteSpace(request.ModeloVeiculo) ? veiculo.Modelo : request.ModeloVeiculo;
            request.AnoVeiculo ??= veiculo.Ano;
        }

        var orcamento = new Orcamento
        {
            ClienteId = request.ClienteId,
            NomeCliente = request.NomeCliente,
            CpfCnpjCliente = request.CpfCnpjCliente,
            TelefoneCliente = request.TelefoneCliente,
            VeiculoId = request.VeiculoId,
            Placa = request.Placa,
            MarcaVeiculo = request.MarcaVeiculo,
            ModeloVeiculo = request.ModeloVeiculo,
            AnoVeiculo = request.AnoVeiculo,
            DataValidade = request.DataValidade ?? DateTime.UtcNow.AddDays(30),
            FormasPagamento = request.FormasPagamento,
            ObservacaoCliente = request.ObservacaoCliente,
            ObservacaoInterna = request.ObservacaoInterna,
            Desconto = request.Desconto,
            Status = StatusOrcamento.Rascunho,
            DataCriacao = DateTime.UtcNow
        };

        orcamento = await _orcamentoRepo.AddAsync(orcamento);
        orcamento.Numero = $"ORC-{orcamento.Id:D4}";
        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
