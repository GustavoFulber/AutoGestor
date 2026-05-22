namespace Dominio.Entities
{
    public class TipoServico
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string ObservacaoPadrao { get; set; } = string.Empty;
        public decimal ValorPadrao { get; set; }
        public string TempoEstimado { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
