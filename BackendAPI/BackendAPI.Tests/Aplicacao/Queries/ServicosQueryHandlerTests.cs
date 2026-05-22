using Aplicacao.Queries.Servicos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Queries
{
    public class GetAllServicosQueryHandlerTests
    {
        private readonly Mock<IServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_SemFiltros_RetornaTodosServicos()
        {
            var servicos = new List<Servico>
            {
                new() { Id = 1, Status = StatusServico.Aberto },
                new() { Id = 2, Status = StatusServico.Finalizado }
            };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(servicos);

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery(), CancellationToken.None);

            Assert.Equal(2, result.Count());
            _repoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltrarPorClienteId_ChamaGetByClienteId()
        {
            var servicos = new List<Servico> { new() { Id = 1, ClienteId = 5 } };
            _repoMock.Setup(r => r.GetByClienteIdAsync(5)).ReturnsAsync(servicos);

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery { ClienteId = 5 }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetByClienteIdAsync(5), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltrarPorVeiculoId_ChamaGetByVeiculoId()
        {
            var servicos = new List<Servico> { new() { Id = 1, VeiculoId = 10 } };
            _repoMock.Setup(r => r.GetByVeiculoIdAsync(10)).ReturnsAsync(servicos);

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery { VeiculoId = 10 }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetByVeiculoIdAsync(10), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltrarPorStatus_ChamaGetByStatus()
        {
            var servicos = new List<Servico> { new() { Id = 1, Status = StatusServico.EmAndamento } };
            _repoMock.Setup(r => r.GetByStatusAsync(StatusServico.EmAndamento)).ReturnsAsync(servicos);

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery { Status = StatusServico.EmAndamento }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetByStatusAsync(StatusServico.EmAndamento), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltrarPorPeriodo_ChamaGetByPeriodo()
        {
            var inicio = new DateTime(2026, 1, 1);
            var fim = new DateTime(2026, 12, 31);
            var servicos = new List<Servico> { new() { Id = 1 } };
            _repoMock.Setup(r => r.GetByPeriodoAsync(inicio, fim)).ReturnsAsync(servicos);

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery { DataInicio = inicio, DataFim = fim }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetByPeriodoAsync(inicio, fim), Times.Once);
        }

        [Fact]
        public async Task Handle_SoDataInicio_SemDataFim_RetornaTodos()
        {
            var inicio = new DateTime(2026, 1, 1);
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Servico> { new() { Id = 1 } });

            var handler = new GetAllServicosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllServicosQuery { DataInicio = inicio }, CancellationToken.None);

            _repoMock.Verify(r => r.GetAllAsync(), Times.Once);
        }
    }

    public class GetServicoByIdQueryHandlerTests
    {
        private readonly Mock<IServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_ServicoEncontrado_RetornaServico()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var handler = new GetServicoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetServicoByIdQuery { Id = 1 }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(1, result!.Id);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_RetornaNull()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);

            var handler = new GetServicoByIdQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetServicoByIdQuery { Id = 99 }, CancellationToken.None);

            Assert.Null(result);
        }
    }
}
