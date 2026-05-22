using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class UpdateOrcamentoCommand : IRequest<Orcamento>
{
    public int Id { get; set; }
    public int? ClienteId { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string CpfCnpjCliente { get; set; } = string.Empty;
    public string TelefoneCliente { get; set; } = string.Empty;
    public int? VeiculoId { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string MarcaVeiculo { get; set; } = string.Empty;
    public string ModeloVeiculo { get; set; } = string.Empty;
    public int? AnoVeiculo { get; set; }
    public DateTime DataValidade { get; set; }
    public string FormasPagamento { get; set; } = string.Empty;
    public string ObservacaoCliente { get; set; } = string.Empty;
    public string ObservacaoInterna { get; set; } = string.Empty;
    public decimal Desconto { get; set; }
}

public class UpdateOrcamentoCommandHandler : IRequestHandler<UpdateOrcamentoCommand, Orcamento>
{
    private readonly IOrcamentoRepository _orcamentoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public UpdateOrcamentoCommandHandler(
        IOrcamentoRepository orcamentoRepo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Orcamento> Handle(UpdateOrcamentoCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS || orcamento.Status == StatusOrcamento.Cancelado)
            throw new InvalidOperationException("Não é possível editar um orçamento convertido em OS ou cancelado.");

        if (request.ClienteId.HasValue)
        {
            var cliente = await _clienteRepo.GetByIdAsync(request.ClienteId.Value)
                ?? throw new KeyNotFoundException("Cliente não encontrado.");

            orcamento.NomeCliente = string.IsNullOrWhiteSpace(request.NomeCliente) ? cliente.Nome : request.NomeCliente;
            orcamento.CpfCnpjCliente = string.IsNullOrWhiteSpace(request.CpfCnpjCliente) ? cliente.CpfCnpj : request.CpfCnpjCliente;
            orcamento.TelefoneCliente = string.IsNullOrWhiteSpace(request.TelefoneCliente) ? (cliente.WhatsApp ?? cliente.Telefone) : request.TelefoneCliente;
        }
        else
        {
            orcamento.NomeCliente = request.NomeCliente;
            orcamento.CpfCnpjCliente = request.CpfCnpjCliente;
            orcamento.TelefoneCliente = request.TelefoneCliente;
        }

        if (request.VeiculoId.HasValue)
        {
            var veiculo = await _veiculoRepo.GetByIdAsync(request.VeiculoId.Value)
                ?? throw new KeyNotFoundException("Veículo não encontrado.");

            orcamento.Placa = string.IsNullOrWhiteSpace(request.Placa) ? veiculo.Placa : request.Placa;
            orcamento.MarcaVeiculo = string.IsNullOrWhiteSpace(request.MarcaVeiculo) ? veiculo.Marca : request.MarcaVeiculo;
            orcamento.ModeloVeiculo = string.IsNullOrWhiteSpace(request.ModeloVeiculo) ? veiculo.Modelo : request.ModeloVeiculo;
            orcamento.AnoVeiculo = request.AnoVeiculo ?? veiculo.Ano;
        }
        else
        {
            orcamento.Placa = request.Placa;
            orcamento.MarcaVeiculo = request.MarcaVeiculo;
            orcamento.ModeloVeiculo = request.ModeloVeiculo;
            orcamento.AnoVeiculo = request.AnoVeiculo;
        }

        orcamento.ClienteId = request.ClienteId;
        orcamento.VeiculoId = request.VeiculoId;
        orcamento.DataValidade = request.DataValidade;
        orcamento.FormasPagamento = request.FormasPagamento;
        orcamento.ObservacaoCliente = request.ObservacaoCliente;
        orcamento.ObservacaoInterna = request.ObservacaoInterna;
        orcamento.Desconto = request.Desconto;
        orcamento.UpdatedAt = DateTime.UtcNow;

        return await _orcamentoRepo.UpdateAsync(orcamento);
    }
}
