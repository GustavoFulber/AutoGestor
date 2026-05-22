using Aplicacao.Queries.Clientes;
using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Queries
{
    public class GetAllClientesQueryHandlerTests
    {
        private readonly Mock<IClienteRepository> _repoMock = new();

        [Fact]
        public async Task Handle_SemFiltro_RetornaTodosClientes()
        {
            var clientes = new List<Cliente>
            {
                new() { Id = 1, Nome = "João", Ativo = true },
                new() { Id = 2, Nome = "Maria", Ativo = false }
            };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(clientes);

            var handler = new GetAllClientesQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllClientesQuery(), CancellationToken.None);

            Assert.Equal(2, result.Count());
            _repoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ApenasAtivosTrue_RetornaClientesAtivos()
        {
            var clientesAtivos = new List<Cliente> { new() { Id = 1, Nome = "João", Ativo = true } };
            _repoMock.Setup(r => r.GetActiveAsync()).ReturnsAsync(clientesAtivos);

            var handler = new GetAllClientesQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllClientesQuery { ApenasAtivos = true }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetActiveAsync(), Times.Once);
            _repoMock.Verify(r => r.GetAllAsync(), Times.Never);
        }

        [Fact]
        public async Task Handle_ListaVazia_RetornaEnumerableVazio()
        {
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Cliente>());

            var handler = new GetAllClientesQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllClientesQuery(), CancellationToken.None);

            Assert.Empty(result);
        }
    }

    public class GetClienteByIdQueryHandlerTests
    {
        private readonly Mock<IClienteRepository> _repoMock = new();

        [Fact]
        public async Task Handle_ClienteEncontrado_RetornaCliente()
        {
            var cliente = new Cliente { Id = 1, Nome = "João" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);

            var handler = new GetClienteByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetClienteByIdQuery { Id = 1 }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("João", result!.Nome);
        }

        [Fact]
        public async Task Handle_ClienteNaoEncontrado_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Cliente?)null);

            var handler = new GetClienteByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetClienteByIdQuery { Id = 99 }, CancellationToken.None);

            Assert.Null(result);
        }
    }

    public class GetAllVeiculosQueryHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RetornaTodosVeiculos()
        {
            var veiculos = new List<Veiculo>
            {
                new() { Id = 1, Placa = "ABC1234" },
                new() { Id = 2, Placa = "XYZ5678" }
            };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(veiculos);

            var handler = new GetAllVeiculosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllVeiculosQuery(), CancellationToken.None);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Handle_ApenasAtivosTrue_RetornaVeiculosAtivos()
        {
            var veiculosAtivos = new List<Veiculo> { new() { Id = 1, Ativo = true } };
            _repoMock.Setup(r => r.GetActiveAsync()).ReturnsAsync(veiculosAtivos);

            var handler = new GetAllVeiculosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllVeiculosQuery { ApenasAtivos = true }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetActiveAsync(), Times.Once);
            _repoMock.Verify(r => r.GetAllAsync(), Times.Never);
        }
    }

    public class GetVeiculoByIdQueryHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_VeiculoEncontrado_RetornaVeiculo()
        {
            var veiculo = new Veiculo { Id = 1, Placa = "ABC1234" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(veiculo);

            var handler = new GetVeiculoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculoByIdQuery { Id = 1 }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("ABC1234", result!.Placa);
        }

        [Fact]
        public async Task Handle_VeiculoNaoEncontrado_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Veiculo?)null);

            var handler = new GetVeiculoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculoByIdQuery { Id = 99 }, CancellationToken.None);

            Assert.Null(result);
        }
    }
}
