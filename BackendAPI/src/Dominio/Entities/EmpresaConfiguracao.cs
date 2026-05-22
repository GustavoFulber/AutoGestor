namespace Dominio.Entities;

public class EmpresaConfiguracao
{
    public int Id { get; set; }
    public string NomeEmpresa { get; set; } = string.Empty;
    public string NomeCurto { get; set; } = string.Empty;
    public string Slogan { get; set; } = string.Empty;
    public string CorPrimaria { get; set; } = "#0f766e";
    public string CorSecundaria { get; set; } = "#000000";
    public string CorTexto { get; set; } = "#ffffff";
    public string LogoUrl { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string HorarioFuncionamento { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
