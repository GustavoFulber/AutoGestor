namespace Dominio.Entities
{
    public class AceiteTermo
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string VersaoPoliticaPrivacidade { get; set; } = string.Empty;
        public string VersaoTermosUso { get; set; } = string.Empty;
        public DateTime DataAceite { get; set; } = DateTime.UtcNow;
        public string Ip { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
    }
}
