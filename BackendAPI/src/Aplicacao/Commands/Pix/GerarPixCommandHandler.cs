using Aplicacao.Helpers;
using Aplicacao.Settings;
using Dominio.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace Aplicacao.Commands.Pix;

public class GerarPixCommandHandler : IRequestHandler<GerarPixCommand, GerarPixResponse>
{
    private readonly IServicoRepository _servicoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IMovimentacaoFinanceiraRepository _movimentacaoRepository;
    private readonly PixSettings _pixSettings;

    public GerarPixCommandHandler(
        IServicoRepository servicoRepository,
        IClienteRepository clienteRepository,
        IMovimentacaoFinanceiraRepository movimentacaoRepository,
        IOptions<PixSettings> pixOptions)
    {
        _servicoRepository = servicoRepository;
        _clienteRepository = clienteRepository;
        _movimentacaoRepository = movimentacaoRepository;
        _pixSettings = pixOptions.Value;
    }

    public async Task<GerarPixResponse> Handle(GerarPixCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_pixSettings.ChavePix))
            throw new InvalidOperationException("Configure a chave Pix da empresa antes de gerar cobranças.");
        if (request.Valor <= 0)
            throw new InvalidOperationException("Não é possível gerar Pix com valor zerado.");

        string txid;
        string descricao;
        string? whatsApp = null;

        switch (request.Origem.ToUpperInvariant())
        {
            case "SERVICO":
                var servico = await _servicoRepository.GetByIdAsync(request.OrigemId);
                if (servico == null)
                    throw new KeyNotFoundException("Serviço não encontrado.");
                var cliente = await _clienteRepository.GetByIdAsync(servico.ClienteId);
                whatsApp = cliente?.WhatsApp?.Trim().Length > 0 ? cliente.WhatsApp : cliente?.Telefone;
                txid = $"SERV{request.OrigemId}";
                descricao = !string.IsNullOrWhiteSpace(request.Descricao)
                    ? request.Descricao
                    : $"Servico {request.OrigemId}";
                break;

            case "MOVIMENTACAO":
                var movimentacao = await _movimentacaoRepository.GetByIdAsync(request.OrigemId);
                if (movimentacao == null)
                    throw new KeyNotFoundException("Movimentação não encontrada.");
                txid = $"FIN{request.OrigemId}";
                descricao = !string.IsNullOrWhiteSpace(request.Descricao)
                    ? request.Descricao
                    : movimentacao.Descricao;
                break;

            default:
                txid = $"AG{DateTime.UtcNow:yyMMddHHmm}";
                descricao = request.Descricao;
                break;
        }

        var pixCopiaECola = PixHelper.GerarPayload(
            _pixSettings.ChavePix,
            _pixSettings.NomeRecebedor,
            _pixSettings.CidadeRecebedor,
            request.Valor,
            txid,
            descricao);

        return new GerarPixResponse
        {
            PixCopiaECola = pixCopiaECola,
            Txid = txid,
            Valor = request.Valor,
            Descricao = descricao,
            WhatsAppCliente = whatsApp
        };
    }
}
