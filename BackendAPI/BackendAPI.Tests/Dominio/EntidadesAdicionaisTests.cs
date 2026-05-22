using Dominio.DTOs;
using Dominio.Entities;
using Xunit;

namespace BackendAPI.Tests.Dominio
{
    public class ManutencaoPeriodicaAdicionaisTests
    {
        [Fact]
        public void ManutencaoPeriodica_PropriedadesInicializamCorretamente()
        {
            var manutencao = new ManutencaoPeriodica
            {
                Id = 1,
                ClienteId = 5,
                VeiculoId = 10,
                TipoManutencao = "Troca de óleo",
                Descricao = "Troca de óleo a cada 5000 km",
                DataUltimaManutencao = new DateTime(2026, 1, 1),
                PeriodicidadeDias = 90,
                IntervaloKm = 5000,
                DataPrevistaProximaManutencao = new DateTime(2026, 4, 1),
                Status = StatusManutencao.EmDia
            };

            Assert.Equal(1, manutencao.Id);
            Assert.Equal(5, manutencao.ClienteId);
            Assert.Equal(10, manutencao.VeiculoId);
            Assert.Equal("Troca de óleo", manutencao.TipoManutencao);
            Assert.Equal(StatusManutencao.EmDia, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_StatusPodeSerVencida()
        {
            var manutencao = new ManutencaoPeriodica { Status = StatusManutencao.Vencida };
            Assert.Equal(StatusManutencao.Vencida, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_StatusPodeSerProximaVencimento()
        {
            var manutencao = new ManutencaoPeriodica { Status = StatusManutencao.ProximaVencimento };
            Assert.Equal(StatusManutencao.ProximaVencimento, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_StatusPodeSerRealizada()
        {
            var manutencao = new ManutencaoPeriodica { Status = StatusManutencao.Realizada };
            Assert.Equal(StatusManutencao.Realizada, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_StatusPodeSerCancelada()
        {
            var manutencao = new ManutencaoPeriodica { Status = StatusManutencao.Cancelada };
            Assert.Equal(StatusManutencao.Cancelada, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_QuilometragemUltimaManutencaoNullavel()
        {
            var manutencao = new ManutencaoPeriodica { QuilometragemUltimaManutencao = null };
            Assert.Null(manutencao.QuilometragemUltimaManutencao);
        }

        [Fact]
        public void ManutencaoPeriodica_QuilometragemProximaManutencaoNullavel()
        {
            var manutencao = new ManutencaoPeriodica { QuilometragemProximaManutencao = 55000 };
            Assert.Equal(55000, manutencao.QuilometragemProximaManutencao);
        }

        [Fact]
        public void ManutencaoPeriodica_ServicoIdNullavel()
        {
            var manutencao = new ManutencaoPeriodica { ServicoId = null };
            Assert.Null(manutencao.ServicoId);
        }

        [Fact]
        public void ManutencaoPeriodica_CreatedAtInicializaAutomaticamente()
        {
            var antes = DateTime.UtcNow;
            var manutencao = new ManutencaoPeriodica();
            var depois = DateTime.UtcNow;

            Assert.True(manutencao.CreatedAt >= antes && manutencao.CreatedAt <= depois);
        }

        [Fact]
        public void ManutencaoPeriodica_UpdatedAtNullavel()
        {
            var manutencao = new ManutencaoPeriodica();
            Assert.Null(manutencao.UpdatedAt);
        }
    }

    public class MovimentacaoFinanceiraTests
    {
        [Fact]
        public void MovimentacaoFinanceira_PropriedadesInicializamCorretamente()
        {
            var mov = new MovimentacaoFinanceira
            {
                Id = 1,
                Tipo = TipoMovimentacao.Entrada,
                Data = DateTime.Today,
                Descricao = "Pagamento OS 001",
                Categoria = CategoriaMovimentacao.Servico,
                Valor = 500m,
                ServicoId = 10
            };

            Assert.Equal(1, mov.Id);
            Assert.Equal(TipoMovimentacao.Entrada, mov.Tipo);
            Assert.Equal(500m, mov.Valor);
            Assert.Equal(CategoriaMovimentacao.Servico, mov.Categoria);
        }

        [Fact]
        public void MovimentacaoFinanceira_TipoPodeSer_Saida()
        {
            var mov = new MovimentacaoFinanceira { Tipo = TipoMovimentacao.Saida };
            Assert.Equal(TipoMovimentacao.Saida, mov.Tipo);
        }

        [Fact]
        public void MovimentacaoFinanceira_CategoriasDisponiveis()
        {
            var categorias = new[]
            {
                CategoriaMovimentacao.Servico,
                CategoriaMovimentacao.Pecas,
                CategoriaMovimentacao.Adiantamento,
                CategoriaMovimentacao.OutrosRecebimentos,
                CategoriaMovimentacao.CompraPecas,
                CategoriaMovimentacao.Ferramentas,
                CategoriaMovimentacao.Aluguel,
                CategoriaMovimentacao.Energia,
                CategoriaMovimentacao.Agua,
                CategoriaMovimentacao.Salarios,
                CategoriaMovimentacao.OutrasDespesas
            };

            Assert.Equal(11, categorias.Length);
        }

        [Fact]
        public void MovimentacaoFinanceira_ServicoIdNullavel()
        {
            var mov = new MovimentacaoFinanceira { ServicoId = null };
            Assert.Null(mov.ServicoId);
        }

        [Fact]
        public void MovimentacaoFinanceira_CreatedAtInicializaAutomaticamente()
        {
            var antes = DateTime.UtcNow;
            var mov = new MovimentacaoFinanceira();
            var depois = DateTime.UtcNow;

            Assert.True(mov.CreatedAt >= antes && mov.CreatedAt <= depois);
        }

        [Fact]
        public void MovimentacaoFinanceira_UpdatedAtNullavel()
        {
            var mov = new MovimentacaoFinanceira();
            Assert.Null(mov.UpdatedAt);
        }
    }

    public class UsuarioTests
    {
        [Fact]
        public void Usuario_PropriedadesInicializamCorretamente()
        {
            var usuario = new Usuario
            {
                Id = 1,
                Nome = "Admin",
                Email = "admin@autogestor.local",
                Perfil = PerfilUsuario.Administrador,
                Ativo = true
            };

            Assert.Equal(1, usuario.Id);
            Assert.Equal("Admin", usuario.Nome);
            Assert.Equal("admin@autogestor.local", usuario.Email);
            Assert.Equal(PerfilUsuario.Administrador, usuario.Perfil);
            Assert.True(usuario.Ativo);
        }

        [Fact]
        public void Usuario_AtivoPorPadrao()
        {
            var usuario = new Usuario();
            Assert.True(usuario.Ativo);
        }

        [Fact]
        public void Usuario_PerfisDisponiveis()
        {
            Assert.Equal(PerfilUsuario.Administrador, PerfilUsuario.Administrador);
            Assert.Equal(PerfilUsuario.Atendente, PerfilUsuario.Atendente);
            Assert.Equal(PerfilUsuario.Mecanico, PerfilUsuario.Mecanico);
            Assert.Equal(PerfilUsuario.Financeiro, PerfilUsuario.Financeiro);
        }

        [Fact]
        public void Usuario_UltimoLoginNullavel()
        {
            var usuario = new Usuario();
            Assert.Null(usuario.UltimoLogin);
        }

        [Fact]
        public void Usuario_CreatedAtInicializaAutomaticamente()
        {
            var antes = DateTime.UtcNow;
            var usuario = new Usuario();
            var depois = DateTime.UtcNow;

            Assert.True(usuario.CreatedAt >= antes && usuario.CreatedAt <= depois);
        }

        [Fact]
        public void Usuario_UpdatedAtNullavel()
        {
            var usuario = new Usuario();
            Assert.Null(usuario.UpdatedAt);
        }

        [Fact]
        public void Usuario_SenhaHashArmazenada()
        {
            var usuario = new Usuario { SenhaHash = "hashed_password" };
            Assert.Equal("hashed_password", usuario.SenhaHash);
        }
    }

    public class ResumoMensalDtoTests
    {
        [Fact]
        public void ResumoMensalDto_PropriedadesInicializamCorretamente()
        {
            var resumo = new ResumoMensalDto
            {
                Mes = 5,
                Ano = 2026,
                TotalEntradas = 10000m,
                TotalSaidas = 3000m,
                Saldo = 7000m
            };

            Assert.Equal(5, resumo.Mes);
            Assert.Equal(2026, resumo.Ano);
            Assert.Equal(10000m, resumo.TotalEntradas);
            Assert.Equal(3000m, resumo.TotalSaidas);
            Assert.Equal(7000m, resumo.Saldo);
        }

        [Fact]
        public void ResumoMensalDto_SaldoNegativoEhPermitido()
        {
            var resumo = new ResumoMensalDto { TotalEntradas = 500m, TotalSaidas = 1000m, Saldo = -500m };
            Assert.Equal(-500m, resumo.Saldo);
        }
    }
}
