using Aplicacao.Queries.Agendamentos;
using Aplicacao.Queries.Orcamentos;
using Aplicacao.Queries.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Queries
{
    public class GetVeiculoByPlacaQueryHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_VeiculoEncontrado_RetornaVeiculo()
        {
            var veiculo = new Veiculo { Id = 1, Placa = "ABC1234" };
            _repoMock.Setup(r => r.GetByPlacaAsync("ABC1234")).ReturnsAsync(veiculo);

            var handler = new GetVeiculoByPlacaQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculoByPlacaQuery { Placa = "ABC1234" }, CancellationToken.None);

            Assert.Equal("ABC1234", result!.Placa);
        }

        [Fact]
        public async Task Handle_PlacaNaoEncontrada_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByPlacaAsync("XYZ9999")).ReturnsAsync((Veiculo?)null);

            var handler = new GetVeiculoByPlacaQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculoByPlacaQuery { Placa = "XYZ9999" }, CancellationToken.None);

            Assert.Null(result);
        }
    }

    public class GetVeiculosByClienteQueryHandlerTests
    {
        private readonly Mock<IVeiculoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RetornaVeiculosDoCliente()
        {
            var veiculos = new List<Veiculo>
            {
                new() { Id = 1, ClienteId = 5 },
                new() { Id = 2, ClienteId = 5 }
            };
            _repoMock.Setup(r => r.GetByClienteIdAsync(5)).ReturnsAsync(veiculos);

            var handler = new GetVeiculosByClienteQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculosByClienteQuery { ClienteId = 5 }, CancellationToken.None);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Handle_ClienteSemVeiculos_RetornaVazio()
        {
            _repoMock.Setup(r => r.GetByClienteIdAsync(99)).ReturnsAsync(new List<Veiculo>());

            var handler = new GetVeiculosByClienteQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetVeiculosByClienteQuery { ClienteId = 99 }, CancellationToken.None);

            Assert.Empty(result);
        }
    }

    public class GetAgendamentoByIdQueryHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AgendamentoEncontrado_Retorna()
        {
            var agendamento = new Agendamento { Id = 1 };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var handler = new GetAgendamentoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAgendamentoByIdQuery { Id = 1 }, CancellationToken.None);

            Assert.Equal(1, result!.Id);
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);

            var handler = new GetAgendamentoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAgendamentoByIdQuery { Id = 99 }, CancellationToken.None);

            Assert.Null(result);
        }
    }

    public class GetOrcamentoByIdQueryHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_OrcamentoEncontrado_Retorna()
        {
            var orcamento = new Orcamento { Id = 1, Numero = "ORC-001" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new GetOrcamentoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetOrcamentoByIdQuery { Id = 1 }, CancellationToken.None);

            Assert.Equal("ORC-001", result!.Numero);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);

            var handler = new GetOrcamentoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetOrcamentoByIdQuery { Id = 99 }, CancellationToken.None);

            Assert.Null(result);
        }
    }
}
