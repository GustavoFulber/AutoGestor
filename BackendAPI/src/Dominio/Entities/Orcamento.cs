namespace Dominio.Entities
{
    public enum StatusOrcamento
    {
        Rascunho = 1,
        Enviado = 2,
        AguardandoAprovacao = 3,
        Aprovado = 4,
        Reprovado = 5,
        Vencido = 6,
        ConvertidoEmOS = 7,
        Cancelado = 8
    }

    public class Orcamento
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataValidade { get; set; }
        public StatusOrcamento Status { get; set; } = StatusOrcamento.Rascunho;

        public int? ClienteId { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public string CpfCnpjCliente { get; set; } = string.Empty;
        public string TelefoneCliente { get; set; } = string.Empty;

        public int? VeiculoId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string MarcaVeiculo { get; set; } = string.Empty;
        public string ModeloVeiculo { get; set; } = string.Empty;
        public int? AnoVeiculo { get; set; }

        public decimal TotalServicos { get; set; }
        public decimal TotalPecas { get; set; }
        public decimal Desconto { get; set; }
        public decimal ValorTotal => TotalServicos + TotalPecas - Desconto;

        public string FormasPagamento { get; set; } = string.Empty;
        public string ObservacaoCliente { get; set; } = string.Empty;
        public string ObservacaoInterna { get; set; } = string.Empty;

        public int? OrdemServicoId { get; set; }

        public bool Arquivado { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public Cliente? Cliente { get; set; }
        public Veiculo? Veiculo { get; set; }
        public Servico? OrdemServico { get; set; }
        public ICollection<ItemServicoOrcamento> ItensServico { get; set; } = new List<ItemServicoOrcamento>();
        public ICollection<ItemPecaOrcamento> ItensPeca { get; set; } = new List<ItemPecaOrcamento>();

        public void RecalcularTotais()
        {
            TotalServicos = ItensServico.Sum(i => i.Quantidade * i.ValorUnitario);
            TotalPecas = ItensPeca.Sum(i => i.Quantidade * i.ValorUnitario);
        }
    }
}
