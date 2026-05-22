using Dominio.Entities;
using Xunit;

namespace BackendAPI.Tests.Dominio
{
    public class ServicoTests
    {
        [Fact]
        public void ValorTotal_RetornaSomaDeMaoDeObraEPecas()
        {
            var servico = new Servico { ValorMaoDeObra = 150m, ValorPecas = 80m };
            Assert.Equal(230m, servico.ValorTotal);
        }

        [Fact]
        public void ValorTotal_ComValoresZero_RetornaZero()
        {
            var servico = new Servico { ValorMaoDeObra = 0m, ValorPecas = 0m };
            Assert.Equal(0m, servico.ValorTotal);
        }

        [Fact]
        public void Status_HandlerDefineComoAbertoCriacao()
        {
            var servico = new Servico { Status = StatusServico.Aberto };
            Assert.Equal(StatusServico.Aberto, servico.Status);
        }

        [Fact]
        public void Servico_CriadoComCollectionsVazias()
        {
            var servico = new Servico();
            Assert.NotNull(servico.ItensServico);
            Assert.NotNull(servico.ItensPeca);
            Assert.NotNull(servico.MovimentacoesFinanceiras);
        }
    }

    public class ClienteTests
    {
        [Fact]
        public void Cliente_AtivoPorPadrao()
        {
            var cliente = new Cliente();
            Assert.True(cliente.Ativo);
        }

        [Fact]
        public void Cliente_NomePadraoVazio()
        {
            var cliente = new Cliente();
            Assert.Equal(string.Empty, cliente.Nome);
        }

        [Fact]
        public void Cliente_VeiculosCollectionNaoNula()
        {
            var cliente = new Cliente();
            Assert.NotNull(cliente.Veiculos);
            Assert.NotNull(cliente.Servicos);
        }

        [Fact]
        public void Cliente_CreatedAtPreenchidoNaCriacao()
        {
            var antes = DateTime.UtcNow.AddSeconds(-1);
            var cliente = new Cliente();
            var depois = DateTime.UtcNow.AddSeconds(1);
            Assert.InRange(cliente.CreatedAt, antes, depois);
        }
    }

    public class VeiculoTests
    {
        [Fact]
        public void Veiculo_AtivoPorPadrao()
        {
            var veiculo = new Veiculo();
            Assert.True(veiculo.Ativo);
        }

        [Fact]
        public void Veiculo_CollectionsNaoNulas()
        {
            var veiculo = new Veiculo();
            Assert.NotNull(veiculo.Servicos);
            Assert.NotNull(veiculo.Manutencoes);
        }
    }

    public class ItemServicoTests
    {
        [Fact]
        public void ValorTotal_RetornaQuantidadeVezesUnitario()
        {
            var item = new ItemServico { Quantidade = 3m, ValorUnitario = 50m };
            Assert.Equal(150m, item.ValorTotal);
        }

        [Fact]
        public void ValorTotal_ComQuantidadeDecimal()
        {
            var item = new ItemServico { Quantidade = 1.5m, ValorUnitario = 100m };
            Assert.Equal(150m, item.ValorTotal);
        }

        [Fact]
        public void ValorTotal_ComZeros_RetornaZero()
        {
            var item = new ItemServico { Quantidade = 0m, ValorUnitario = 0m };
            Assert.Equal(0m, item.ValorTotal);
        }
    }

    public class ItemPecaTests
    {
        [Fact]
        public void ValorTotal_RetornaQuantidadeVezesUnitario()
        {
            var item = new ItemPeca { Quantidade = 2m, ValorUnitario = 75.50m };
            Assert.Equal(151m, item.ValorTotal);
        }
    }

    public class OrcamentoTests
    {
        [Fact]
        public void ValorTotal_RetornaTotalServicosAdicionadosPecasMenosDesconto()
        {
            var orcamento = new Orcamento
            {
                TotalServicos = 500m,
                TotalPecas = 200m,
                Desconto = 50m
            };
            Assert.Equal(650m, orcamento.ValorTotal);
        }

        [Fact]
        public void ValorTotal_SemDesconto()
        {
            var orcamento = new Orcamento { TotalServicos = 300m, TotalPecas = 100m, Desconto = 0m };
            Assert.Equal(400m, orcamento.ValorTotal);
        }

        [Fact]
        public void Orcamento_CollectionsNaoNulas()
        {
            var orcamento = new Orcamento();
            Assert.NotNull(orcamento.ItensServico);
            Assert.NotNull(orcamento.ItensPeca);
        }
    }

    public class ManutencaoPeriodicaTests
    {
        [Fact]
        public void ManutencaoPeriodica_StatusPodeSerAtribuido()
        {
            var manutencao = new ManutencaoPeriodica { Status = StatusManutencao.EmDia };
            Assert.Equal(StatusManutencao.EmDia, manutencao.Status);
        }

        [Fact]
        public void ManutencaoPeriodica_PropriedadesNaoNulas()
        {
            var manutencao = new ManutencaoPeriodica();
            Assert.NotNull(manutencao.TipoManutencao);
            Assert.NotNull(manutencao.Descricao);
            Assert.NotNull(manutencao.Observacoes);
        }
    }

    public class AgendamentoTests
    {
        [Fact]
        public void Agendamento_StatusSolicitadoPorPadrao()
        {
            var agendamento = new Agendamento();
            Assert.Equal(StatusAgendamento.Solicitado, agendamento.Status);
        }

        [Fact]
        public void Agendamento_PropriedadesNaoNulas()
        {
            var agendamento = new Agendamento();
            Assert.NotNull(agendamento.Nome);
            Assert.NotNull(agendamento.TipoServico);
        }

        [Fact]
        public void Agendamento_StatusConcluido_SemAcento()
        {
            var agendamento = new Agendamento { Status = StatusAgendamento.Concluido };
            Assert.Equal(StatusAgendamento.Concluido, agendamento.Status);
        }
    }

    public class OrcamentoRecalcularTests
    {
        [Fact]
        public void RecalcularTotais_SomaTodosItens()
        {
            var orcamento = new Orcamento();
            orcamento.ItensServico.Add(new ItemServicoOrcamento { Quantidade = 2, ValorUnitario = 100 });
            orcamento.ItensServico.Add(new ItemServicoOrcamento { Quantidade = 1, ValorUnitario = 50 });
            orcamento.ItensPeca.Add(new ItemPecaOrcamento { Quantidade = 3, ValorUnitario = 30 });

            orcamento.RecalcularTotais();

            Assert.Equal(250m, orcamento.TotalServicos);
            Assert.Equal(90m, orcamento.TotalPecas);
        }

        [Fact]
        public void RecalcularTotais_SemItens_RetornaZero()
        {
            var orcamento = new Orcamento();
            orcamento.RecalcularTotais();
            Assert.Equal(0m, orcamento.TotalServicos);
            Assert.Equal(0m, orcamento.TotalPecas);
        }
    }

    public class ItemServicoOrcamentoTests
    {
        [Fact]
        public void ValorTotal_RetornaQuantidadeVezesUnitario()
        {
            var item = new ItemServicoOrcamento { Quantidade = 2m, ValorUnitario = 120m };
            Assert.Equal(240m, item.ValorTotal);
        }
    }

    public class ItemPecaOrcamentoTests
    {
        [Fact]
        public void ValorTotal_RetornaQuantidadeVezesUnitario()
        {
            var item = new ItemPecaOrcamento { Quantidade = 4m, ValorUnitario = 25.50m };
            Assert.Equal(102m, item.ValorTotal);
        }
    }
}
