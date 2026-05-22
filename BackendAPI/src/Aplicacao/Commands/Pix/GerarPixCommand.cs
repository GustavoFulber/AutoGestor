using MediatR;

namespace Aplicacao.Commands.Pix;

public class GerarPixCommand : IRequest<GerarPixResponse>
{
    public string Origem { get; set; } = string.Empty;
    public int OrigemId { get; set; }
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
}

public class GerarPixResponse
{
    public string PixCopiaECola { get; set; } = string.Empty;
    public string Txid { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? WhatsAppCliente { get; set; }
}
