namespace Dominio.Entities
{
    public enum PerfilUsuario
    {
        Administrador = 1,
        Atendente = 2,
        Mecanico = 3,
        Financeiro = 4
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? UltimoLogin { get; set; }
        public bool Anonimizado { get; set; } = false;
        public DateTime? DataAnonimizacao { get; set; }
    }
}
