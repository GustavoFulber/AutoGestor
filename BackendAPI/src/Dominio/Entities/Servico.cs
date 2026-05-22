namespace Dominio.Entities
{
    public enum StatusServico
    {
        Aberto = 1,
        EmAndamento = 2,
        AguardandoPeca = 3,
        Finalizado = 4,
        Cancelado = 5
    }

    public class Servico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int VeiculoId { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string DescricaoProblema { get; set; } = string.Empty;
        public string ServicosRealizados { get; set; } = string.Empty;
        public string PecasUtilizadas { get; set; } = string.Empty;
        public decimal ValorMaoDeObra { get; set; }
        public decimal ValorPecas { get; set; }
        public decimal ValorTotal => ValorMaoDeObra + ValorPecas;
        public StatusServico Status { get; set; }
        public DateTime? DataPrevista { get; set; }
        public int? Quilometragem { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public string ObservacoesCliente { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Cliente Cliente { get; set; } = null!;
        public Veiculo Veiculo { get; set; } = null!;
        public ICollection<MovimentacaoFinanceira> MovimentacoesFinanceiras { get; set; } = new List<MovimentacaoFinanceira>();
        public ICollection<ItemServico> ItensServico { get; set; } = new List<ItemServico>();
        public ICollection<ItemPeca> ItensPeca { get; set; } = new List<ItemPeca>();
    }
}
