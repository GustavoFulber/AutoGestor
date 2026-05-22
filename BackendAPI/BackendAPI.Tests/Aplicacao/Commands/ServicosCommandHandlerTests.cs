using Aplicacao.Commands.Servicos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class CreateServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private CreateServicoCommandHandler CriarHandler() =>
            new(_servicoRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_CriaServicoComSucesso()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculo = new Veiculo { Id = 10, ClienteId = 1, Ativo = true };
            var servicoCriado = new Servico { Id = 100, ClienteId = 1, VeiculoId = 10 };

            var command = new CreateServicoCommand
            {
                ClienteId = 1, VeiculoId = 10,
                DescricaoProblema = "Motor falhando",
                ValorMaoDeObra = 200m, ValorPecas = 150m
            };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>())).ReturnsAsync(servicoCriado);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(100, result.Id);
            _servicoRepoMock.Verify(r => r.AddAsync(It.IsAny<Servico>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ClienteNaoEncontrado_LancaExcecao()
        {
            _clienteRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Cliente?)null);
            var command = new CreateServicoCommand { ClienteId = 99, VeiculoId = 1 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ClienteInativo_LancaExcecao()
        {
            var clienteInativo = new Cliente { Id = 1, Ativo = false };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(clienteInativo);
            var command = new CreateServicoCommand { ClienteId = 1 };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_VeiculoNaoEncontrado_LancaExcecao()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Veiculo?)null);
            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_VeiculoInativo_LancaExcecao()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculoInativo = new Veiculo { Id = 10, ClienteId = 1, Ativo = false };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculoInativo);
            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 10 };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_VeiculoDeOutroCliente_LancaExcecao()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculoOutroCliente = new Veiculo { Id = 10, ClienteId = 2, Ativo = true };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculoOutroCliente);
            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 10 };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorMaoDeObraNegativo_LancaExcecao()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculo = new Veiculo { Id = 10, ClienteId = 1, Ativo = true };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 10, ValorMaoDeObra = -1m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorPecasNegativo_LancaExcecao()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculo = new Veiculo { Id = 10, ClienteId = 1, Ativo = true };
            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 10, ValorPecas = -5m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCriadoComStatusAberto()
        {
            var cliente = new Cliente { Id = 1, Ativo = true };
            var veiculo = new Veiculo { Id = 10, ClienteId = 1, Ativo = true };
            Servico? servicoPassado = null;

            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>()))
                .Callback<Servico>(s => servicoPassado = s)
                .ReturnsAsync(new Servico { Id = 1 });

            var command = new CreateServicoCommand { ClienteId = 1, VeiculoId = 10, DescricaoProblema = "Teste" };
            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(StatusServico.Aberto, servicoPassado!.Status);
        }
    }

    public class AtualizarStatusServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AtualizaStatusComSucesso()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new AtualizarStatusServicoCommand { Id = 1, NovoStatus = StatusServico.EmAndamento };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(StatusServico.EmAndamento, result.Status);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);
            var command = new AtualizarStatusServicoCommand { Id = 99, NovoStatus = StatusServico.EmAndamento };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCancelado_NaoPodeAlterarStatus()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AtualizarStatusServicoCommand { Id = 1, NovoStatus = StatusServico.EmAndamento };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoFinalizado_SoPodeCancelar()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Finalizado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AtualizarStatusServicoCommand { Id = 1, NovoStatus = StatusServico.EmAndamento };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoFinalizado_PodeCancelar()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Finalizado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new AtualizarStatusServicoCommand { Id = 1, NovoStatus = StatusServico.Cancelado };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(StatusServico.Cancelado, result.Status);
        }

        [Fact]
        public async Task Handle_QuandoFinalizado_PreencheDataConclusao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.EmAndamento };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new AtualizarStatusServicoCommand { Id = 1, NovoStatus = StatusServico.Finalizado };
            var handler = new AtualizarStatusServicoCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(servico.DataConclusao);
        }
    }

    public class FinalizarServicoCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IMovimentacaoFinanceiraRepository> _movimentacaoRepoMock = new();

        private FinalizarServicoCommandHandler CriarHandler() =>
            new(_servicoRepoMock.Object, _movimentacaoRepoMock.Object);

        [Fact]
        public async Task Handle_FinalizaServicoComMovimentacao()
        {
            var servico = new Servico
            {
                Id = 1, Status = StatusServico.EmAndamento,
                ValorMaoDeObra = 200m, ValorPecas = 100m,
                ItensServico = new List<ItemServico> { new() { Descricao = "Serviço 1" } },
                ItensPeca = new List<ItemPeca>()
            };
            var movCriada = new MovimentacaoFinanceira { Id = 1 };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _movimentacaoRepoMock.Setup(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>())).ReturnsAsync(movCriada);

            var command = new FinalizarServicoCommand { Id = 1, GerarMovimentacaoFinanceira = true };
            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(StatusServico.Finalizado, result.Status);
            _movimentacaoRepoMock.Verify(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);
            var command = new FinalizarServicoCommand { Id = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoJaFinalizado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Finalizado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new FinalizarServicoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCancelado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Cancelado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new FinalizarServicoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemItensEValorZero_LancaExcecao()
        {
            var servico = new Servico
            {
                Id = 1, Status = StatusServico.EmAndamento,
                ValorMaoDeObra = 0m, ValorPecas = 0m,
                ItensServico = new List<ItemServico>(),
                ItensPeca = new List<ItemPeca>()
            };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new FinalizarServicoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemGerarMovimentacao_NaoChamaMovimentacaoRepo()
        {
            var servico = new Servico
            {
                Id = 1, Status = StatusServico.EmAndamento,
                ValorMaoDeObra = 100m, ValorPecas = 0m,
                ItensServico = new List<ItemServico> { new() },
                ItensPeca = new List<ItemPeca>()
            };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new FinalizarServicoCommand { Id = 1, GerarMovimentacaoFinanceira = false };
            await CriarHandler().Handle(command, CancellationToken.None);

            _movimentacaoRepoMock.Verify(r => r.AddAsync(It.IsAny<MovimentacaoFinanceira>()), Times.Never);
        }
    }
}
