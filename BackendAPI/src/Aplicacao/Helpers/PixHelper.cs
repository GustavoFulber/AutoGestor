using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Aplicacao.Helpers;

public static class PixHelper
{
    public static string GerarPayload(string chavePix, string nomeRecebedor, string cidadeRecebedor, decimal valor, string txid, string descricao = "")
    {
        if (string.IsNullOrWhiteSpace(chavePix))
            throw new ArgumentException("Configure a chave Pix da empresa antes de gerar cobranças.");
        if (string.IsNullOrWhiteSpace(nomeRecebedor))
            throw new ArgumentException("Informe o nome do recebedor nas configurações Pix.");
        if (string.IsNullOrWhiteSpace(cidadeRecebedor))
            throw new ArgumentException("Informe a cidade do recebedor nas configurações Pix.");
        if (valor <= 0)
            throw new ArgumentException("Não é possível gerar Pix com valor zerado.");

        var nome = SanitizarTexto(nomeRecebedor, 25);
        var cidade = SanitizarTexto(cidadeRecebedor, 15);
        var txidSanitizado = SanitizarTexto(txid, 25).Replace(" ", "");
        var descSanitizada = SanitizarTexto(descricao, 40);

        var mai = Campo("00", "br.gov.bcb.pix") + Campo("01", chavePix);
        if (!string.IsNullOrEmpty(descSanitizada))
            mai += Campo("02", descSanitizada);

        var adt = Campo("05", txidSanitizado);

        var payload =
            Campo("00", "01") +
            Campo("26", mai) +
            Campo("52", "0000") +
            Campo("53", "986") +
            Campo("54", valor.ToString("F2", CultureInfo.InvariantCulture)) +
            Campo("58", "BR") +
            Campo("59", nome) +
            Campo("60", cidade) +
            Campo("62", adt) +
            "6304";

        var crc = CalcularCRC16(payload);
        return payload + crc;
    }

    private static string Campo(string id, string valor) =>
        $"{id}{valor.Length:D2}{valor}";

    private static string SanitizarTexto(string texto, int tamanhoMax)
    {
        if (string.IsNullOrEmpty(texto)) return "";

        var normalizado = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        var resultado = sb.ToString().Normalize(NormalizationForm.FormC);
        resultado = Regex.Replace(resultado, @"[^a-zA-Z0-9 \-\/\.]", "");
        resultado = resultado.Trim();

        return resultado.Length > tamanhoMax ? resultado[..tamanhoMax].Trim() : resultado;
    }

    private static string CalcularCRC16(string payload)
    {
        var bytes = Encoding.UTF8.GetBytes(payload);
        ushort crc = 0xFFFF;
        foreach (var b in bytes)
        {
            crc ^= (ushort)(b << 8);
            for (var i = 0; i < 8; i++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
        }
        return crc.ToString("X4");
    }
}
