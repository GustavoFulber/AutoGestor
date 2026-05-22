using Aplicacao.Commands.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class CreateVeiculoCommandHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CriaVeiculoComSucesso()
        {
            var command = new CreateVeiculoCommand
            {
                ClienteId = 1, Placa = "ABC1234", Marca = "Toyota",
                Modelo = "Corolla", Ano = 2022
            };
            var veiculoCriado = new Veiculo { Id = 1, Placa = "ABC1234" };

            _repoMock.Setup(r => r.GetByPlacaAsync("ABC1234")).ReturnsAsync((Veiculo?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Veiculo>())).ReturnsAsync(veiculoCriado);

            var handler = new CreateVeiculoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(1, result.Id);
            Assert.Equal("ABC1234", result.Placa);
        }

        [Fact]
        public async Task Handle_PlacaDuplicada_LancaExcecao()
        {
            var command = new CreateVeiculoCommand { Placa = "ABC1234" };
            var veiculoExistente = new Veiculo { Id = 2, Placa = "ABC1234" };

            _repoMock.Setup(r => r.GetByPlacaAsync("ABC1234")).ReturnsAsync(veiculoExistente);

            var handler = new CreateVeiculoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_VeiculoCriadoComAtivoTrue()
        {
            var command = new CreateVeiculoCommand { Placa = "XYZ9999", Marca = "Honda", Modelo = "Civic", Ano = 2020 };
            Veiculo? veiculoPassado = null;

            _repoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Veiculo>()))
                .Callback<Veiculo>(v => veiculoPassado = v)
                .ReturnsAsync(new Veiculo { Id = 1 });

            var handler = new CreateVeiculoCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.True(veiculoPassado!.Ativo);
        }

        [Fact]
        public async Task Handle_PopulaPropriedadesCorretamente()
        {
            var command = new CreateVeiculoCommand
            {
                ClienteId = 5, Placa = "DEF5678", Marca = "Ford",
                Modelo = "Ka", Ano = 2019, Cor = "Verde petróleo", QuilometragemAtual = 50000
            };
            Veiculo? veiculoPassado = null;

            _repoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Veiculo>()))
                .Callback<Veiculo>(v => veiculoPassado = v)
                .ReturnsAsync(new Veiculo { Id = 2 });

            var handler = new CreateVeiculoCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.Equal(5, veiculoPassado!.ClienteId);
            Assert.Equal("DEF5678", veiculoPassado.Placa);
            Assert.Equal("Ford", veiculoPassado.Marca);
            Assert.Equal("Verde petróleo", veiculoPassado.Cor);
            Assert.Equal(50000, veiculoPassado.QuilometragemAtual);
        }
    }

    public class DeleteVeiculoCommandHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_DeletaVeiculoComSucesso()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            var handler = new DeleteVeiculoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new DeleteVeiculoCommand { Id = 1 }, CancellationToken.None);
            Assert.True(result);
        }

        [Fact]
        public async Task Handle_VeiculoNaoExiste_RetornaFalse()
        {
            _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);
            var handler = new DeleteVeiculoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new DeleteVeiculoCommand { Id = 99 }, CancellationToken.None);
            Assert.False(result);
        }
    }
}
