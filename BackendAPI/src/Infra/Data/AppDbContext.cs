using Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<ItemServico> ItensServico { get; set; }
        public DbSet<ItemPeca> ItensPeca { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<MovimentacaoFinanceira> MovimentacoesFinanceiras { get; set; }
        public DbSet<ManutencaoPeriodica> ManutencoesPeriodicas { get; set; }
        public DbSet<EmpresaConfiguracao> EmpresaConfiguracoes { get; set; }
        public DbSet<Orcamento> Orcamentos { get; set; }
        public DbSet<ItemServicoOrcamento> ItensServicoOrcamento { get; set; }
        public DbSet<ItemPecaOrcamento> ItensPecaOrcamento { get; set; }
        public DbSet<PecaBase> PecasBase { get; set; }
        public DbSet<TipoServico> TiposServico { get; set; }
        public DbSet<AceiteTermo> AceitesTermos { get; set; }
        public DbSet<SolicitacaoLgpd> SolicitacoesLgpd { get; set; }
        public DbSet<RecuperacaoSenha> RecuperacoesSenha { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.Property(e => e.WhatsApp).HasMaxLength(20);
                entity.Property(e => e.CpfCnpj).HasMaxLength(20);
                entity.Property(e => e.Endereco).HasMaxLength(500);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.HasIndex(e => e.CpfCnpj).IsUnique();
            });

            modelBuilder.Entity<Veiculo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Placa).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Marca).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Modelo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Cor).HasMaxLength(50);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.HasIndex(e => e.Placa).IsUnique();
                entity.HasOne(e => e.Cliente).WithMany(c => c.Veiculos).HasForeignKey(e => e.ClienteId);
            });

            modelBuilder.Entity<Servico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DescricaoProblema).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.ServicosRealizados).HasMaxLength(1000);
                entity.Property(e => e.PecasUtilizadas).HasMaxLength(1000);
                entity.Property(e => e.ValorMaoDeObra).HasPrecision(18, 2);
                entity.Property(e => e.ValorPecas).HasPrecision(18, 2);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.Property(e => e.ObservacoesCliente).HasMaxLength(1000);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Cliente).WithMany(c => c.Servicos).HasForeignKey(e => e.ClienteId);
                entity.HasOne(e => e.Veiculo).WithMany(v => v.Servicos).HasForeignKey(e => e.VeiculoId);
            });

            modelBuilder.Entity<ItemServico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Quantidade).HasPrecision(18, 3);
                entity.Property(e => e.ValorUnitario).HasPrecision(18, 2);
                entity.Property(e => e.Observacao).HasMaxLength(500);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Servico).WithMany(s => s.ItensServico).HasForeignKey(e => e.ServicoId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ItemPeca>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Referencia).HasMaxLength(100);
                entity.Property(e => e.Quantidade).HasPrecision(18, 3);
                entity.Property(e => e.ValorUnitario).HasPrecision(18, 2);
                entity.Property(e => e.Observacao).HasMaxLength(500);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Servico).WithMany(s => s.ItensPeca).HasForeignKey(e => e.ServicoId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Agendamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Cpf).HasMaxLength(20);
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.Property(e => e.WhatsApp).HasMaxLength(20);
                entity.Property(e => e.Placa).HasMaxLength(10);
                entity.Property(e => e.Marca).HasMaxLength(100);
                entity.Property(e => e.Modelo).HasMaxLength(100);
                entity.Property(e => e.TipoServico).HasMaxLength(200);
                entity.Property(e => e.DescricaoProblema).HasMaxLength(1000);
                entity.Property(e => e.HorarioDesejado).HasMaxLength(10);
                entity.Property(e => e.HorarioFim).HasMaxLength(10);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId).IsRequired(false);
                entity.HasOne(e => e.Veiculo).WithMany().HasForeignKey(e => e.VeiculoId).IsRequired(false);
                entity.HasOne(e => e.Servico).WithMany().HasForeignKey(e => e.ServicoId).IsRequired(false);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.SenhaHash).IsRequired().HasMaxLength(255);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<MovimentacaoFinanceira>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Valor).HasPrecision(18, 2);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.HasOne(e => e.Servico).WithMany(s => s.MovimentacoesFinanceiras).HasForeignKey(e => e.ServicoId);
            });

            modelBuilder.Entity<ManutencaoPeriodica>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoManutencao).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId);
                entity.HasOne(e => e.Veiculo).WithMany(v => v.Manutencoes).HasForeignKey(e => e.VeiculoId);
                entity.HasOne(e => e.Servico).WithMany().HasForeignKey(e => e.ServicoId);
            });

            modelBuilder.Entity<Orcamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Numero).HasMaxLength(20);
                entity.Property(e => e.NomeCliente).HasMaxLength(200);
                entity.Property(e => e.CpfCnpjCliente).HasMaxLength(20);
                entity.Property(e => e.TelefoneCliente).HasMaxLength(20);
                entity.Property(e => e.Placa).HasMaxLength(10);
                entity.Property(e => e.MarcaVeiculo).HasMaxLength(100);
                entity.Property(e => e.ModeloVeiculo).HasMaxLength(100);
                entity.Property(e => e.TotalServicos).HasPrecision(18, 2);
                entity.Property(e => e.TotalPecas).HasPrecision(18, 2);
                entity.Property(e => e.Desconto).HasPrecision(18, 2);
                entity.Property(e => e.FormasPagamento).HasMaxLength(500);
                entity.Property(e => e.ObservacaoCliente).HasMaxLength(1000);
                entity.Property(e => e.ObservacaoInterna).HasMaxLength(1000);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Cliente).WithMany().HasForeignKey(e => e.ClienteId).IsRequired(false);
                entity.HasOne(e => e.Veiculo).WithMany().HasForeignKey(e => e.VeiculoId).IsRequired(false);
                entity.HasOne(e => e.OrdemServico).WithMany().HasForeignKey(e => e.OrdemServicoId).IsRequired(false);
            });

            modelBuilder.Entity<ItemServicoOrcamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Quantidade).HasPrecision(18, 3);
                entity.Property(e => e.ValorUnitario).HasPrecision(18, 2);
                entity.Property(e => e.Observacao).HasMaxLength(500);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Orcamento).WithMany(o => o.ItensServico).HasForeignKey(e => e.OrcamentoId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ItemPecaOrcamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Referencia).HasMaxLength(100);
                entity.Property(e => e.Quantidade).HasPrecision(18, 3);
                entity.Property(e => e.ValorUnitario).HasPrecision(18, 2);
                entity.Property(e => e.Observacao).HasMaxLength(500);
                entity.Ignore(e => e.ValorTotal);
                entity.HasOne(e => e.Orcamento).WithMany(o => o.ItensPeca).HasForeignKey(e => e.OrcamentoId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PecaBase>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Descricao).HasMaxLength(1000);
                entity.Property(e => e.ObservacaoPadrao).HasMaxLength(1000);
                entity.Property(e => e.ValorPadrao).HasPrecision(18, 2);
                entity.Property(e => e.Referencia).HasMaxLength(100);
                entity.Property(e => e.Unidade).HasMaxLength(50);
                entity.Property(e => e.Categoria).HasMaxLength(100);
            });

            modelBuilder.Entity<TipoServico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Descricao).HasMaxLength(1000);
                entity.Property(e => e.ObservacaoPadrao).HasMaxLength(1000);
                entity.Property(e => e.ValorPadrao).HasPrecision(18, 2);
                entity.Property(e => e.TempoEstimado).HasMaxLength(50);
                entity.Property(e => e.Categoria).HasMaxLength(100);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.Property(e => e.Anonimizado).HasDefaultValue(false);
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(e => e.Anonimizado).HasDefaultValue(false);
            });

            modelBuilder.Entity<AceiteTermo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.VersaoPoliticaPrivacidade).IsRequired().HasMaxLength(20);
                entity.Property(e => e.VersaoTermosUso).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Ip).HasMaxLength(50);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.HasOne(e => e.Usuario).WithMany().HasForeignKey(e => e.UsuarioId);
            });

            modelBuilder.Entity<SolicitacaoLgpd>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(2000);
                entity.Property(e => e.Resposta).HasMaxLength(2000);
                entity.HasOne(e => e.Usuario).WithMany().HasForeignKey(e => e.UsuarioId);
            });

            modelBuilder.Entity<EmpresaConfiguracao>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NomeEmpresa).IsRequired().HasMaxLength(200);
                entity.Property(e => e.NomeCurto).HasMaxLength(50);
                entity.Property(e => e.Slogan).HasMaxLength(300);
                entity.Property(e => e.CorPrimaria).HasMaxLength(20);
                entity.Property(e => e.CorSecundaria).HasMaxLength(20);
                entity.Property(e => e.CorTexto).HasMaxLength(20);
                entity.Property(e => e.LogoUrl).HasMaxLength(500);
                entity.Property(e => e.Telefone).HasMaxLength(30);
                entity.Property(e => e.WhatsApp).HasMaxLength(30);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.Endereco).HasMaxLength(500);
                entity.Property(e => e.HorarioFuncionamento).HasMaxLength(500);
            });

            modelBuilder.Entity<RecuperacaoSenha>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(512);
                entity.HasOne(e => e.Usuario).WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.TokenHash);
            });
        }
    }
}
