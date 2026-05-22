using Aplicacao.Commands.Empresa;
using Aplicacao.Commands.PecasBase;
using Aplicacao.Commands.TiposServico;
using Aplicacao.Queries.Agendamentos;
using Aplicacao.Queries.Empresa;
using Aplicacao.Queries.Orcamentos;
using Aplicacao.Queries.PecasBase;
using Aplicacao.Queries.TiposServico;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Queries
{
    public class GetAllAgendamentosQueryHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_SemFiltros_RetornaTodos()
        {
            var agendamentos = new List<Agendamento> { new() { Id = 1 }, new() { Id = 2 } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(agendamentos);

            var handler = new GetAllAgendamentosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllAgendamentosQuery(), CancellationToken.None);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Handle_FiltroStatus_ChamaGetByStatus()
        {
            var agendamentos = new List<Agendamento> { new() { Status = StatusAgendamento.Aprovado } };
            _repoMock.Setup(r => r.GetByStatusAsync(StatusAgendamento.Aprovado)).ReturnsAsync(agendamentos);

            var handler = new GetAllAgendamentosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(
                new GetAllAgendamentosQuery { Status = StatusAgendamento.Aprovado }, CancellationToken.None);

            Assert.Single(result);
            _repoMock.Verify(r => r.GetByStatusAsync(StatusAgendamento.Aprovado), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltroData_ChamaGetByData()
        {
            var data = new DateTime(2026, 6, 15);
            var agendamentos = new List<Agendamento> { new() { DataDesejada = data } };
            _repoMock.Setup(r => r.GetByDataAsync(data)).ReturnsAsync(agendamentos);

            var handler = new GetAllAgendamentosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllAgendamentosQuery { Data = data }, CancellationToken.None);

            _repoMock.Verify(r => r.GetByDataAsync(data), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltroAvancadoComPlaca_ChamaGetByFiltros()
        {
            _repoMock.Setup(r => r.GetByFiltrosAsync(
                It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<StatusAgendamento?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
                .ReturnsAsync(new List<Agendamento>());

            var handler = new GetAllAgendamentosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllAgendamentosQuery { Placa = "ABC1234" }, CancellationToken.None);

            _repoMock.Verify(r => r.GetByFiltrosAsync(
                null, null, null, null, "ABC1234", null), Times.Once);
        }
    }

    public class GetAllOrcamentosQueryHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_SemFiltros_RetornaTodos()
        {
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Orcamento> { new() { Id = 1 } });

            var handler = new GetAllOrcamentosQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetAllOrcamentosQuery(), CancellationToken.None);

            Assert.Single(result);
        }

        [Fact]
        public async Task Handle_FiltroClienteId_ChamaGetByClienteId()
        {
            _repoMock.Setup(r => r.GetByClienteIdAsync(5)).ReturnsAsync(new List<Orcamento>());

            var handler = new GetAllOrcamentosQueryHandler(_repoMock.Object);
            await handler.Handle(new GetAllOrcamentosQuery { ClienteId = 5 }, CancellationToken.None);

            _repoMock.Verify(r => r.GetByClienteIdAsync(5), Times.Once);
        }

        [Fact]
        public async Task Handle_FiltroStatus_ChamaGetByStatus()
        {
            _repoMock.Setup(r => r.GetByStatusAsync(StatusOrcamento.Aprovado)).ReturnsAsync(new List<Orcamento>());

            var handler = new GetAllOrcamentosQueryHandler(_repoMock.Object);
            await handler.Handle(new GetAllOrcamentosQuery { Status = StatusOrcamento.Aprovado }, CancellationToken.None);

            _repoMock.Verify(r => r.GetByStatusAsync(StatusOrcamento.Aprovado), Times.Once);
        }
    }

    public class GetEmpresaConfiguracaoQueryHandlerTests
    {
        private readonly Mock<IEmpresaConfiguracaoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_ConfiguracaoEncontrada_RetornaConfig()
        {
            var config = new EmpresaConfiguracao { NomeEmpresa = "AutoGestor" };
            _repoMock.Setup(r => r.GetAsync()).ReturnsAsync(config);

            var handler = new GetEmpresaConfiguracaoQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetEmpresaConfiguracaoQuery(), CancellationToken.None);

            Assert.Equal("AutoGestor", result!.NomeEmpresa);
        }

        [Fact]
        public async Task Handle_SemConfiguracao_RetornaNull()
        {
            _repoMock.Setup(r => r.GetAsync()).ReturnsAsync((EmpresaConfiguracao?)null);

            var handler = new GetEmpresaConfiguracaoQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new GetEmpresaConfiguracaoQuery(), CancellationToken.None);

            Assert.Null(result);
        }
    }

    public class SearchPecasBaseQueryHandlerTests
    {
        private readonly Mock<IPecaBaseRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RetornaPecasEncontradas()
        {
            var pecas = new List<PecaBase> { new() { Nome = "Filtro de óleo" } };
            _repoMock.Setup(r => r.SearchAsync("filtro", 10)).ReturnsAsync(pecas);

            var handler = new SearchPecasBaseQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new SearchPecasBaseQuery { Busca = "filtro" }, CancellationToken.None);

            Assert.Single(result);
        }
    }

    public class SearchTiposServicoQueryHandlerTests
    {
        private readonly Mock<ITipoServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RetornaTiposEncontrados()
        {
            var tipos = new List<TipoServico> { new() { Nome = "Troca de óleo" } };
            _repoMock.Setup(r => r.SearchAsync("troca", 10)).ReturnsAsync(tipos);

            var handler = new SearchTiposServicoQueryHandler(_repoMock.Object);
            var result = await handler.Handle(new SearchTiposServicoQuery { Busca = "troca" }, CancellationToken.None);

            Assert.Single(result);
        }
    }

    public class SaveEmpresaConfiguracaoCommandHandlerTests
    {
        private readonly Mock<IEmpresaConfiguracaoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_SalvaConfiguracaoComSucesso()
        {
            var config = new EmpresaConfiguracao { NomeEmpresa = "AutoGestor" };
            _repoMock.Setup(r => r.SaveAsync(It.IsAny<EmpresaConfiguracao>())).ReturnsAsync(config);

            var command = new SaveEmpresaConfiguracaoCommand { NomeEmpresa = "AutoGestor" };
            var handler = new SaveEmpresaConfiguracaoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("AutoGestor", result.NomeEmpresa);
        }

        [Fact]
        public async Task Handle_NomeVazio_LancaExcecao()
        {
            var command = new SaveEmpresaConfiguracaoCommand { NomeEmpresa = "" };
            var handler = new SaveEmpresaConfiguracaoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_CorPrimariaPadrao_QuandoVazia()
        {
            EmpresaConfiguracao? configPassada = null;
            _repoMock.Setup(r => r.SaveAsync(It.IsAny<EmpresaConfiguracao>()))
                .Callback<EmpresaConfiguracao>(c => configPassada = c)
                .ReturnsAsync(new EmpresaConfiguracao());

            var command = new SaveEmpresaConfiguracaoCommand { NomeEmpresa = "Empresa", CorPrimaria = "" };
            var handler = new SaveEmpresaConfiguracaoCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.Equal("#0f766e", configPassada!.CorPrimaria);
        }
    }

    public class CreatePecaBaseCommandHandlerTests
    {
        private readonly Mock<IPecaBaseRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CriaPecaBase()
        {
            var peca = new PecaBase { Id = 1, Nome = "Filtro de óleo" };
            _repoMock.Setup(r => r.GetByNomeExatoAsync("Filtro de óleo")).ReturnsAsync((PecaBase?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<PecaBase>())).ReturnsAsync(peca);

            var command = new CreatePecaBaseCommand { Nome = "Filtro de óleo" };
            var handler = new CreatePecaBaseCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Filtro de óleo", result.Nome);
        }

        [Fact]
        public async Task Handle_NomeVazio_LancaExcecao()
        {
            var command = new CreatePecaBaseCommand { Nome = "" };
            var handler = new CreatePecaBaseCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_JaExiste_RetornaExistente()
        {
            var pecaExistente = new PecaBase { Id = 5, Nome = "Filtro de óleo" };
            _repoMock.Setup(r => r.GetByNomeExatoAsync("Filtro de óleo")).ReturnsAsync(pecaExistente);

            var command = new CreatePecaBaseCommand { Nome = "Filtro de óleo" };
            var handler = new CreatePecaBaseCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(5, result.Id);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<PecaBase>()), Times.Never);
        }
    }

    public class CreateTipoServicoCommandHandlerTests
    {
        private readonly Mock<ITipoServicoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CriaTipoServico()
        {
            var tipo = new TipoServico { Id = 1, Nome = "Troca de óleo" };
            _repoMock.Setup(r => r.GetByNomeExatoAsync("Troca de óleo")).ReturnsAsync((TipoServico?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<TipoServico>())).ReturnsAsync(tipo);

            var command = new CreateTipoServicoCommand { Nome = "Troca de óleo" };
            var handler = new CreateTipoServicoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Troca de óleo", result.Nome);
        }

        [Fact]
        public async Task Handle_NomeVazio_LancaExcecao()
        {
            var command = new CreateTipoServicoCommand { Nome = "" };
            var handler = new CreateTipoServicoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_JaExiste_RetornaExistente()
        {
            var tipoExistente = new TipoServico { Id = 3, Nome = "Troca de óleo" };
            _repoMock.Setup(r => r.GetByNomeExatoAsync("Troca de óleo")).ReturnsAsync(tipoExistente);

            var command = new CreateTipoServicoCommand { Nome = "Troca de óleo" };
            var handler = new CreateTipoServicoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(3, result.Id);
        }
    }
}
