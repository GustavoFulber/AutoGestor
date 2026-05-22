using Aplicacao.Commands.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class UpdateVeiculoCommandHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AtualizaVeiculoComSucesso()
        {
            var veiculoExistente = new Veiculo { Id = 1, Placa = "ABC1234" };
            var command = new UpdateVeiculoCommand
            {
                Id = 1, Placa = "ABC1234", Marca = "Toyota", Modelo = "Corolla",
                Ano = 2022, Cor = "Prata", QuilometragemAtual = 60000, Ativo = true
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(veiculoExistente);
            _repoMock.Setup(r => r.GetByPlacaAsync("ABC1234")).ReturnsAsync(veiculoExistente);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Veiculo>())).ReturnsAsync(veiculoExistente);

            var handler = new UpdateVeiculoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Veiculo>()), Times.Once);
        }

        [Fact]
        public async Task Handle_VeiculoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Veiculo?)null);
            var command = new UpdateVeiculoCommand { Id = 99, Placa = "XYZ" };

            var handler = new UpdateVeiculoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_PlacaDuplicadaDeOutroVeiculo_LancaExcecao()
        {
            var veiculoAtual = new Veiculo { Id = 1, Placa = "ABC1234" };
            var outroVeiculo = new Veiculo { Id = 2, Placa = "XYZ5678" };
            var command = new UpdateVeiculoCommand { Id = 1, Placa = "XYZ5678" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(veiculoAtual);
            _repoMock.Setup(r => r.GetByPlacaAsync("XYZ5678")).ReturnsAsync(outroVeiculo);

            var handler = new UpdateVeiculoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AtualizaUpdatedAt()
        {
            var veiculoExistente = new Veiculo { Id = 1, Placa = "ABC1234" };
            var command = new UpdateVeiculoCommand { Id = 1, Placa = "ABC1234", Ativo = true };
            Veiculo? veiculoPassado = null;

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(veiculoExistente);
            _repoMock.Setup(r => r.GetByPlacaAsync("ABC1234")).ReturnsAsync(veiculoExistente);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Veiculo>()))
                .Callback<Veiculo>(v => veiculoPassado = v)
                .ReturnsAsync(veiculoExistente);

            var handler = new UpdateVeiculoCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(veiculoPassado!.UpdatedAt);
        }
    }
}
