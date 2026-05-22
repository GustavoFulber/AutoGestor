namespace Dominio.Entities
{
    public enum TipoMovimentacao
    {
        Entrada = 1,
        Saida = 2
    }

    public enum CategoriaMovimentacao
    {
        Servico = 1,
        Pecas = 2,
        Adiantamento = 3,
        OutrosRecebimentos = 4,
        CompraPecas = 5,
        Ferramentas = 6,
        Aluguel = 7,
        Energia = 8,
        Agua = 9,
        Salarios = 10,
        OutrasDespesas = 11
    }

    public class MovimentacaoFinanceira
    {
        public int Id { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        public DateTime Data { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public CategoriaMovimentacao Categoria { get; set; }
        public decimal Valor { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public int? ServicoId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Servico? Servico { get; set; }
    }
}
