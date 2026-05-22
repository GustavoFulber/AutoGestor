using Aplicacao.Commands.Servicos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class UpdateServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private UpdateServicoCommandHandler CriarHandler() =>
            new(_servicoRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_AtualizaServicoComSucesso()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto, VeiculoId = 10 };
            var command = new UpdateServicoCommand
            {
                Id = 1, DescricaoProblema = "Motor falhando", Status = StatusServico.EmAndamento,
                ValorMaoDeObra = 200m, ValorPecas = 0m
            };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            _servicoRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Servico>()), Times.AtLeastOnce);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);
            var command = new UpdateServicoCommand { Id = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCancelado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Cancelado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            var command = new UpdateServicoCommand { Id = 1 };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorMaoDeObraNegativo_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            var command = new UpdateServicoCommand { Id = 1, ValorMaoDeObra = -10m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ComQuilometragem_AtualizaVeiculo()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto, VeiculoId = 10 };
            var veiculo = new Veiculo { Id = 10, QuilometragemAtual = 50000 };
            var command = new UpdateServicoCommand { Id = 1, Quilometragem = 60000 };

            _servicoRepoMock.SetupSequence(r => r.GetByIdAsync(1))
                .ReturnsAsync(servico)
                .ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            _veiculoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Veiculo>())).ReturnsAsync(veiculo);

            await CriarHandler().Handle(command, CancellationToken.None);

            _veiculoRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Veiculo>()), Times.Once);
        }

        [Fact]
        public async Task Handle_StatusFinalizado_PreencheDataConclusao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.EmAndamento, DataConclusao = null };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new UpdateServicoCommand { Id = 1, Status = StatusServico.Finalizado };
            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.NotNull(servico.DataConclusao);
        }
    }

    public class DeleteServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_DeletaServicoComSucesso()
        {
            var servico = new Servico
            {
                Id = 1, MovimentacoesFinanceiras = new List<MovimentacaoFinanceira>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            var handler = new DeleteServicoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new DeleteServicoCommand { Id = 1 }, CancellationToken.None);

            Assert.True(result);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);
            var handler = new DeleteServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new DeleteServicoCommand { Id = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ComMovimentacoes_NaoPodeDeletar()
        {
            var servico = new Servico
            {
                Id = 1,
                MovimentacoesFinanceiras = new List<MovimentacaoFinanceira>
                {
                    new() { Id = 1, Valor = 100m }
                }
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var handler = new DeleteServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new DeleteServicoCommand { Id = 1 }, CancellationToken.None));
        }
    }

    public class RegistrarPagamentoServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IMovimentacaoFinanceiraRepository> _movRepoMock = new();

        private RegistrarPagamentoServicoCommandHandler CriarHandler() =>
            new(_servicoRepoMock.Object, _movRepoMock.Object);

        [Fact]
        public async Task Handle_RegistraPagamentoComSucesso()
        {
            var servico = new Servico { Id = 1, ValorMaoDeObra = 500m, ValorPecas = 200m };
            var movCriada = new MovimentacaoFinanceira { Id = 1 };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _movRepoMock.Setup(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>())).ReturnsAsync(movCriada);

            var command = new RegistrarPagamentoServicoCommand { Id = 1, Valor = 700m };
            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(700m, result.Valor);
            _movRepoMock.Verify(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new RegistrarPagamentoServicoCommand { Id = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorZero_LancaExcecao()
        {
            var servico = new Servico { Id = 1, ValorMaoDeObra = 0m, ValorPecas = 0m };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new RegistrarPagamentoServicoCommand { Id = 1, Valor = 0m }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemValorInformado_UsaValorTotalServico()
        {
            var servico = new Servico { Id = 1, ValorMaoDeObra = 300m, ValorPecas = 100m };
            MovimentacaoFinanceira? movPassada = null;
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _movRepoMock.Setup(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>()))
                .Callback<MovimentacaoFinanceira>(m => movPassada = m)
                .ReturnsAsync(new MovimentacaoFinanceira());

            await CriarHandler().Handle(new RegistrarPagamentoServicoCommand { Id = 1 }, CancellationToken.None);

            Assert.Equal(400m, movPassada!.Valor);
        }
    }
}
