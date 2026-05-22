using Aplicacao.Commands.Orcamentos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class ConverterOrcamentoEmOSCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _orcRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private ConverterOrcamentoEmOSCommandHandler CriarHandler() =>
            new(_orcRepoMock.Object, _servicoRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_ConverteComanClienteEVeiculoExistentes()
        {
            var orcamento = new Orcamento
            {
                Id = 1, ClienteId = 5, VeiculoId = 10, Numero = "ORC-001",
                Status = StatusOrcamento.Aprovado,
                ItensServico = new List<ItemServicoOrcamento> { new() { Descricao = "Revisão" } },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            var servicoCriado = new Servico { Id = 100 };

            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>())).ReturnsAsync(servicoCriado);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servicoCriado);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(100)).ReturnsAsync(servicoCriado);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var result = await CriarHandler().Handle(
                new ConverterOrcamentoEmOSCommand { OrcamentoId = 1 }, CancellationToken.None);

            Assert.Equal(100, result.Id);
            Assert.Equal(StatusOrcamento.ConvertidoEmOS, orcamento.Status);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _orcRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new ConverterOrcamentoEmOSCommand { OrcamentoId = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoJaConvertido_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.ConvertidoEmOS, OrdemServicoId = 50 };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new ConverterOrcamentoEmOSCommand { OrcamentoId = 1 }, CancellationToken.None));

            Assert.Contains("CONVERTED", ex.Message);
        }

        [Fact]
        public async Task Handle_OrcamentoCancelado_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Cancelado };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new ConverterOrcamentoEmOSCommand { OrcamentoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemItens_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1, Status = StatusOrcamento.Aprovado,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new ConverterOrcamentoEmOSCommand { OrcamentoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemClienteENomeFornecido_CriaNovoCliente()
        {
            var orcamento = new Orcamento
            {
                Id = 1, ClienteId = null, VeiculoId = null, Numero = "ORC-002",
                Status = StatusOrcamento.Aprovado,
                Placa = "ABC1234",
                ItensServico = new List<ItemServicoOrcamento> { new() { Descricao = "Alinhamento" } },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            var novoCliente = new Cliente { Id = 99 };
            var novoVeiculo = new Veiculo { Id = 88, Placa = "ABC1234" };
            var servico = new Servico { Id = 200 };

            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _clienteRepoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>())).ReturnsAsync(novoCliente);
            _veiculoRepoMock.Setup(r => r.AddAsync(It.IsAny<Veiculo>())).ReturnsAsync(novoVeiculo);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(200)).ReturnsAsync(servico);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var result = await CriarHandler().Handle(
                new ConverterOrcamentoEmOSCommand { OrcamentoId = 1, NomeCliente = "José Silva" }, CancellationToken.None);

            _clienteRepoMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
            _veiculoRepoMock.Verify(r => r.AddAsync(It.IsAny<Veiculo>()), Times.Once);
        }

        [Fact]
        public async Task Handle_SemClienteESemNome_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1, ClienteId = null, Status = StatusOrcamento.Aprovado,
                ItensServico = new List<ItemServicoOrcamento> { new() },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new ConverterOrcamentoEmOSCommand { OrcamentoId = 1 }, CancellationToken.None));

            Assert.Contains("MISSING_CLIENTE", ex.Message);
        }
    }
}
