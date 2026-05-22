namespace Dominio.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string CpfCnpj { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public bool Anonimizado { get; set; } = false;
        public DateTime? DataAnonimizacao { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
        public ICollection<Servico> Servicos { get; set; } = new List<Servico>();
    }
}
