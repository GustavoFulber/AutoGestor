namespace Dominio.Entities
{
    public enum TipoSolicitacaoLgpd
    {
        ConfirmacaoTratamento = 1,
        AcessoDados = 2,
        CorrecaoDados = 3,
        ExclusaoDados = 4,
        AnonimizacaoDados = 5,
        RevogacaoConsentimento = 6,
        InformacoesCompartilhamento = 7,
        Portabilidade = 8,
        Outro = 9
    }

    public enum StatusSolicitacaoLgpd
    {
        Aberta = 1,
        EmAnalise = 2,
        Concluida = 3,
        RecusadaJustificadamente = 4
    }

    public class SolicitacaoLgpd
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public TipoSolicitacaoLgpd TipoSolicitacao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public StatusSolicitacaoLgpd Status { get; set; } = StatusSolicitacaoLgpd.Aberta;
        public string Resposta { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
        public DateTime? ConcluidoEm { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}
