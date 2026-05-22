namespace Dominio.Entities
{
    public class Veiculo
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Cor { get; set; } = string.Empty;
        public int QuilometragemAtual { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Cliente Cliente { get; set; } = null!;
        public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
        public ICollection<ManutencaoPeriodica> Manutencoes { get; set; } = new List<ManutencaoPeriodica>();
    }
}
