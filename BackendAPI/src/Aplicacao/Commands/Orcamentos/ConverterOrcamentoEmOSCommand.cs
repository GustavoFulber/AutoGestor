using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Orcamentos;

public class ConverterOrcamentoEmOSCommand : IRequest<Servico>
{
    public int OrcamentoId { get; set; }
    public int? ClienteId { get; set; }
    public int? VeiculoId { get; set; }
    public string? NomeCliente { get; set; }
    public string? CpfCnpjCliente { get; set; }
    public string? TelefoneCliente { get; set; }
    public string? Placa { get; set; }
    public string? MarcaVeiculo { get; set; }
    public string? ModeloVeiculo { get; set; }
    public int? AnoVeiculo { get; set; }
}

public class ConverterOrcamentoEmOSCommandHandler : IRequestHandler<ConverterOrcamentoEmOSCommand, Servico>
{
    private readonly IOrcamentoRepository _orcamentoRepo;
    private readonly IServicoRepository _servicoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IVeiculoRepository _veiculoRepo;

    public ConverterOrcamentoEmOSCommandHandler(
        IOrcamentoRepository orcamentoRepo,
        IServicoRepository servicoRepo,
        IClienteRepository clienteRepo,
        IVeiculoRepository veiculoRepo)
    {
        _orcamentoRepo = orcamentoRepo;
        _servicoRepo = servicoRepo;
        _clienteRepo = clienteRepo;
        _veiculoRepo = veiculoRepo;
    }

    public async Task<Servico> Handle(ConverterOrcamentoEmOSCommand request, CancellationToken cancellationToken)
    {
        var orcamento = await _orcamentoRepo.GetByIdAsync(request.OrcamentoId)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (orcamento.Status == StatusOrcamento.ConvertidoEmOS)
            throw new InvalidOperationException($"CONVERTED:{orcamento.OrdemServicoId}");

        if (orcamento.Status == StatusOrcamento.Cancelado)
            throw new InvalidOperationException("Não é possível converter um orçamento cancelado em Ordem de Serviço.");

        if (!orcamento.ItensServico.Any() && !orcamento.ItensPeca.Any())
            throw new InvalidOperationException("O orçamento precisa ter pelo menos um item para ser convertido em OS.");

        var clienteId = request.ClienteId ?? orcamento.ClienteId;
        var veiculoId = request.VeiculoId ?? orcamento.VeiculoId;

        if (!clienteId.HasValue)
        {
            if (string.IsNullOrWhiteSpace(request.NomeCliente))
                throw new InvalidOperationException("MISSING_CLIENTE");

            var novoCliente = new Cliente
            {
                Nome = request.NomeCliente!,
                CpfCnpj = request.CpfCnpjCliente ?? string.Empty,
                Telefone = request.TelefoneCliente ?? string.Empty,
                WhatsApp = request.TelefoneCliente ?? string.Empty
            };
            novoCliente = await _clienteRepo.AddAsync(novoCliente);
            clienteId = novoCliente.Id;

            orcamento.ClienteId = clienteId;
            orcamento.NomeCliente = novoCliente.Nome;
        }

        if (!veiculoId.HasValue)
        {
            if (string.IsNullOrWhiteSpace(request.Placa) && string.IsNullOrWhiteSpace(orcamento.Placa))
                throw new InvalidOperationException("MISSING_VEICULO");

            var placa = request.Placa ?? orcamento.Placa;
            var marca = request.MarcaVeiculo ?? orcamento.MarcaVeiculo;
            var modelo = request.ModeloVeiculo ?? orcamento.ModeloVeiculo;
            var ano = request.AnoVeiculo ?? orcamento.AnoVeiculo ?? DateTime.Now.Year;

            var novoVeiculo = new Veiculo
            {
                ClienteId = clienteId!.Value,
                Placa = placa,
                Marca = !string.IsNullOrWhiteSpace(marca) ? marca : "Não informado",
                Modelo = !string.IsNullOrWhiteSpace(modelo) ? modelo : "Não informado",
                Ano = ano
            };
            novoVeiculo = await _veiculoRepo.AddAsync(novoVeiculo);
            veiculoId = novoVeiculo.Id;

            orcamento.VeiculoId = veiculoId;
            orcamento.Placa = novoVeiculo.Placa;
        }

        var descricao = new System.Text.StringBuilder();
        if (orcamento.ItensServico.Any())
        {
            descricao.AppendLine("Serviços do orçamento:");
            foreach (var item in orcamento.ItensServico)
                descricao.AppendLine($"- {item.Descricao}");
        }

        var servico = new Servico
        {
            ClienteId = clienteId!.Value,
            VeiculoId = veiculoId!.Value,
            DataEntrada = DateTime.UtcNow,
            DescricaoProblema = descricao.ToString().Trim(),
            ObservacoesCliente = orcamento.ObservacaoCliente,
            Observacoes = $"Gerado a partir do orçamento {orcamento.Numero}.",
            ValorMaoDeObra = orcamento.TotalServicos,
            ValorPecas = orcamento.TotalPecas,
            Status = StatusServico.Aberto
        };

        servico = await _servicoRepo.AddAsync(servico);

        foreach (var itemServico in orcamento.ItensServico)
        {
            servico.ItensServico.Add(new ItemServico
            {
                ServicoId = servico.Id,
                Descricao = itemServico.Descricao,
                Quantidade = itemServico.Quantidade,
                ValorUnitario = itemServico.ValorUnitario,
                Observacao = itemServico.Observacao
            });
        }

        foreach (var itemPeca in orcamento.ItensPeca)
        {
            servico.ItensPeca.Add(new ItemPeca
            {
                ServicoId = servico.Id,
                Descricao = itemPeca.Descricao,
                Referencia = itemPeca.Referencia,
                Quantidade = itemPeca.Quantidade,
                ValorUnitario = itemPeca.ValorUnitario,
                Observacao = itemPeca.Observacao
            });
        }

        await _servicoRepo.UpdateAsync(servico);

        orcamento.OrdemServicoId = servico.Id;
        orcamento.Status = StatusOrcamento.ConvertidoEmOS;
        orcamento.UpdatedAt = DateTime.UtcNow;
        await _orcamentoRepo.UpdateAsync(orcamento);

        return await _servicoRepo.GetByIdAsync(servico.Id) ?? servico;
    }
}
