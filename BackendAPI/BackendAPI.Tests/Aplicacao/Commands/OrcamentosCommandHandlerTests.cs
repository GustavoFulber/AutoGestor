using Aplicacao.Commands.Orcamentos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class CreateOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _orcRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private CreateOrcamentoCommandHandler CriarHandler() =>
            new(_orcRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_CriaOrcamentoSemClienteVeiculo()
        {
            var orcamento = new Orcamento { Id = 1 };
            var command = new CreateOrcamentoCommand
            {
                NomeCliente = "José", Placa = "ABC1234", MarcaVeiculo = "Ford"
            };

            _orcRepoMock.Setup(r => r.AddAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(1, result.Id);
            _orcRepoMock.Verify(r => r.AddAsync(It.IsAny<Orcamento>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ComClienteId_BuscaClienteEPopulaDados()
        {
            var cliente = new Cliente { Id = 5, Nome = "Maria", CpfCnpj = "111.111.111-11", Telefone = "45999" };
            var orcamento = new Orcamento { Id = 1 };
            var command = new CreateOrcamentoCommand { ClienteId = 5 };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(cliente);
            _orcRepoMock.Setup(r => r.AddAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Maria", command.NomeCliente);
        }

        [Fact]
        public async Task Handle_ClienteIdInvalido_LancaExcecao()
        {
            _clienteRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Cliente?)null);
            var command = new CreateOrcamentoCommand { ClienteId = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_VeiculoIdInvalido_LancaExcecao()
        {
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Veiculo?)null);
            var command = new CreateOrcamentoCommand { VeiculoId = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoCriadoComStatusRascunho()
        {
            Orcamento? orcPassado = null;
            var orcRetornado = new Orcamento { Id = 1 };
            var command = new CreateOrcamentoCommand { NomeCliente = "Teste" };

            _orcRepoMock.Setup(r => r.AddAsync(It.IsAny<Orcamento>()))
                .Callback<Orcamento>(o => orcPassado = o)
                .ReturnsAsync(orcRetornado);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcRetornado);

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(StatusOrcamento.Rascunho, orcPassado!.Status);
        }

        [Fact]
        public async Task Handle_SemDataValidade_DefinePadrao30Dias()
        {
            Orcamento? orcPassado = null;
            var orcRetornado = new Orcamento { Id = 1 };
            var command = new CreateOrcamentoCommand { NomeCliente = "Teste", DataValidade = null };

            _orcRepoMock.Setup(r => r.AddAsync(It.IsAny<Orcamento>()))
                .Callback<Orcamento>(o => orcPassado = o)
                .ReturnsAsync(orcRetornado);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcRetornado);

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.True(orcPassado!.DataValidade > DateTime.UtcNow.AddDays(25));
        }
    }

    public class AprovarOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AprovaOrcamentoComItens()
        {
            var orcamento = new Orcamento
            {
                Id = 1, Status = StatusOrcamento.AguardandoAprovacao,
                ItensServico = new List<ItemServicoOrcamento> { new() },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var handler = new AprovarOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new AprovarOrcamentoCommand { Id = 1 }, CancellationToken.None);

            Assert.Equal(StatusOrcamento.Aprovado, result.Status);
        }

        [Fact]
        public async Task Handle_OrcamentoCancelado_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AprovarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AprovarOrcamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoJaConvertidoEmOS_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.ConvertidoEmOS };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AprovarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AprovarOrcamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemItens_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1, Status = StatusOrcamento.AguardandoAprovacao,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AprovarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AprovarOrcamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);

            var handler = new AprovarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new AprovarOrcamentoCommand { Id = 99 }, CancellationToken.None));
        }
    }

    public class CancelarOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CancelaOrcamento()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.AguardandoAprovacao };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var handler = new CancelarOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new CancelarOrcamentoCommand { Id = 1 }, CancellationToken.None);

            Assert.Equal(StatusOrcamento.Cancelado, result.Status);
        }

        [Fact]
        public async Task Handle_OrcamentoConvertidoEmOS_NaoPodeCancelar()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.ConvertidoEmOS };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new CancelarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new CancelarOrcamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);

            var handler = new CancelarOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new CancelarOrcamentoCommand { Id = 99 }, CancellationToken.None));
        }
    }
}
