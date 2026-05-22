namespace Dominio.Entities
{
    public enum StatusManutencao
    {
        EmDia = 1,
        ProximaVencimento = 2,
        Vencida = 3,
        Realizada = 4,
        Cancelada = 5
    }

    public class ManutencaoPeriodica
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int VeiculoId { get; set; }
        public int? ServicoId { get; set; }
        public string TipoManutencao { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataUltimaManutencao { get; set; }
        public int? QuilometragemUltimaManutencao { get; set; }
        public int PeriodicidadeDias { get; set; }
        public int? IntervaloKm { get; set; }
        public int? KmAvisoAntecipado { get; set; }
        public int? QuilometragemProximaManutencao { get; set; }
        public DateTime DataPrevistaProximaManutencao { get; set; }
        public StatusManutencao Status { get; set; }
        public string MotivoStatus { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Cliente? Cliente { get; set; }
        public Veiculo? Veiculo { get; set; }
        public Servico? Servico { get; set; }
    }
}
