namespace Dominio.Entities
{
    public class PecaBase
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string ObservacaoPadrao { get; set; } = string.Empty;
        public decimal ValorPadrao { get; set; }
        public string Referencia { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
