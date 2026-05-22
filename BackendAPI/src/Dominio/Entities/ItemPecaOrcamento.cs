namespace Dominio.Entities
{
    public class ItemPecaOrcamento
    {
        public int Id { get; set; }
        public int OrcamentoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal => Quantidade * ValorUnitario;
        public string Observacao { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Orcamento Orcamento { get; set; } = null!;
    }
}
