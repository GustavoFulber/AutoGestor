namespace Dominio.Entities;

public enum StatusAgendamento
{
    Solicitado = 1,
    Aprovado = 2,
    Reagendado = 3,
    Cancelado = 4,
    Concluido = 5,
    Agendado = 6
}

public class Agendamento
{
    public int Id { get; set; }
    public int? ClienteId { get; set; }
    public int? VeiculoId { get; set; }
    public int? ServicoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string TipoServico { get; set; } = string.Empty;
    public string DescricaoProblema { get; set; } = string.Empty;
    public DateTime DataDesejada { get; set; }
    public string HorarioDesejado { get; set; } = string.Empty;
    public string HorarioFim { get; set; } = string.Empty;
    public StatusAgendamento Status { get; set; } = StatusAgendamento.Solicitado;
    public string Observacoes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Cliente? Cliente { get; set; }
    public Veiculo? Veiculo { get; set; }
    public Servico? Servico { get; set; }
}
