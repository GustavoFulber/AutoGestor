using Aplicacao.Commands.Agendamentos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class CreateAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _agendRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private CreateAgendamentoCommandHandler CriarHandler() =>
            new(_agendRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_CriaAgendamentoComSucesso()
        {
            var agendamento = new Agendamento { Id = 1 };
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "12345678909", TipoServico = "Troca de óleo",
                DataDesejada = DateTime.Today.AddDays(1)
            };

            _clienteRepoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _veiculoRepoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _agendRepoMock.Setup(r => r.AddAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task Handle_NomeVazio_LancaExcecao()
        {
            var command = new CreateAgendamentoCommand
            {
                Nome = "", Cpf = "123", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(1)
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_CpfVazio_LancaExcecao()
        {
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(1)
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_TipoServicoVazio_LancaExcecao()
        {
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "12345678909", TipoServico = "",
                DataDesejada = DateTime.Today.AddDays(1)
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_DataNoPassado_LancaExcecao()
        {
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "123", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(-1)
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_CriadoInternamente_StatusAgendado()
        {
            Agendamento? agendPassado = null;
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "123", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(1), CriadoInternamente = true
            };

            _clienteRepoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _veiculoRepoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _agendRepoMock.Setup(r => r.AddAsync(It.IsAny<Agendamento>()))
                .Callback<Agendamento>(a => agendPassado = a)
                .ReturnsAsync(new Agendamento());

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(StatusAgendamento.Agendado, agendPassado!.Status);
        }

        [Fact]
        public async Task Handle_CriadoExternamente_StatusSolicitado()
        {
            Agendamento? agendPassado = null;
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "123", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(1), CriadoInternamente = false
            };

            _clienteRepoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _veiculoRepoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _agendRepoMock.Setup(r => r.AddAsync(It.IsAny<Agendamento>()))
                .Callback<Agendamento>(a => agendPassado = a)
                .ReturnsAsync(new Agendamento());

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(StatusAgendamento.Solicitado, agendPassado!.Status);
        }

        [Fact]
        public async Task Handle_ClienteExistente_AssociaClienteId()
        {
            Agendamento? agendPassado = null;
            var clienteEncontrado = new Cliente { Id = 42 };
            var command = new CreateAgendamentoCommand
            {
                Nome = "João", Cpf = "12345678909", TipoServico = "Troca",
                DataDesejada = DateTime.Today.AddDays(1)
            };

            _clienteRepoMock.Setup(r => r.GetByCpfCnpjAsync("12345678909")).ReturnsAsync(clienteEncontrado);
            _veiculoRepoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _agendRepoMock.Setup(r => r.AddAsync(It.IsAny<Agendamento>()))
                .Callback<Agendamento>(a => agendPassado = a)
                .ReturnsAsync(new Agendamento());

            await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal(42, agendPassado!.ClienteId);
        }
    }

    public class AprovarAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AprovaAgendamento()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var handler = new AprovarAgendamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new AprovarAgendamentoCommand { Id = 1 }, CancellationToken.None);

            Assert.Equal(StatusAgendamento.Aprovado, result.Status);
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);
            var handler = new AprovarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new AprovarAgendamentoCommand { Id = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoCancelado_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var handler = new AprovarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AprovarAgendamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoConcluido_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Concluido };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var handler = new AprovarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AprovarAgendamentoCommand { Id = 1 }, CancellationToken.None));
        }
    }

    public class CancelarAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CancelaAgendamento()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var handler = new CancelarAgendamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new CancelarAgendamentoCommand { Id = 1, Motivo = "Desistência" }, CancellationToken.None);

            Assert.Equal(StatusAgendamento.Cancelado, result.Status);
        }

        [Fact]
        public async Task Handle_AgendamentoJaCancelado_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var handler = new CancelarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new CancelarAgendamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoConcluido_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Concluido };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var handler = new CancelarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new CancelarAgendamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ComMotivo_AdicionaMotivoObservacoes()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado, Observacoes = "" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var handler = new CancelarAgendamentoCommandHandler(_repoMock.Object);
            await handler.Handle(new CancelarAgendamentoCommand { Id = 1, Motivo = "Cliente desistiu" }, CancellationToken.None);

            Assert.Contains("Cliente desistiu", agendamento.Observacoes);
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);
            var handler = new CancelarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new CancelarAgendamentoCommand { Id = 99 }, CancellationToken.None));
        }
    }

    public class EditarAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _agendRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private EditarAgendamentoCommandHandler CriarHandler() =>
            new(_agendRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_EditaAgendamento()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            var command = new EditarAgendamentoCommand
            {
                Id = 1, Nome = "João Novo", Cpf = "12345678909",
                TipoServico = "Revisão", DataDesejada = DateTime.Today.AddDays(2)
            };

            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _clienteRepoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _veiculoRepoMock.Setup(r => r.GetByPlacaAsync(It.IsAny<string>())).ReturnsAsync((Veiculo?)null);
            _agendRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("João Novo", agendamento.Nome);
        }

        [Fact]
        public async Task Handle_AgendamentoCancelado_NaoPermiteEditar()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Cancelado };
            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var command = new EditarAgendamentoCommand { Id = 1, TipoServico = "Revisão" };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_TipoServicoVazio_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var command = new EditarAgendamentoCommand { Id = 1, TipoServico = "" };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_LancaExcecao()
        {
            _agendRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);
            var command = new EditarAgendamentoCommand { Id = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }
    }
}
