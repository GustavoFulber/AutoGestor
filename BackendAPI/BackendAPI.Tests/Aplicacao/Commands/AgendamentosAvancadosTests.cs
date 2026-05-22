using Aplicacao.Commands.Agendamentos;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class ReagendarAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_ReagendaComSucesso()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            var command = new ReagendarAgendamentoCommand
            {
                Id = 1, NovaData = DateTime.Today.AddDays(3), NovoHorario = "10:00"
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var handler = new ReagendarAgendamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(StatusAgendamento.Reagendado, result.Status);
        }

        [Fact]
        public async Task Handle_AgendamentoCancelado_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var command = new ReagendarAgendamentoCommand { Id = 1, NovaData = DateTime.Today.AddDays(1) };
            var handler = new ReagendarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoConcluido_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Concluido };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var command = new ReagendarAgendamentoCommand { Id = 1, NovaData = DateTime.Today.AddDays(1) };
            var handler = new ReagendarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_DataNoPassado_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Solicitado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            var command = new ReagendarAgendamentoCommand { Id = 1, NovaData = DateTime.Today.AddDays(-1) };
            var handler = new ReagendarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);
            var command = new ReagendarAgendamentoCommand { Id = 99 };
            var handler = new ReagendarAgendamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }

    public class CreateOSFromAgendamentoCommandHandlerTests
    {
        private readonly Mock<IAgendamentoRepository> _agendRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private CreateOSFromAgendamentoCommandHandler CriarHandler() =>
            new(_agendRepoMock.Object, _servicoRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_CriaOSParaAgendamentoComClienteEVeiculo()
        {
            var agendamento = new Agendamento
            {
                Id = 1, ClienteId = 5, VeiculoId = 10,
                Status = StatusAgendamento.Aprovado, TipoServico = "Revisão"
            };
            var servico = new Servico { Id = 100 };

            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _agendRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var result = await CriarHandler().Handle(new CreateOSFromAgendamentoCommand { AgendamentoId = 1 }, CancellationToken.None);

            Assert.Equal(100, result.Id);
            Assert.Equal(StatusAgendamento.Concluido, agendamento.Status);
        }

        [Fact]
        public async Task Handle_AgendamentoNaoEncontrado_LancaExcecao()
        {
            _agendRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Agendamento?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new CreateOSFromAgendamentoCommand { AgendamentoId = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoCancelado_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, Status = StatusAgendamento.Cancelado };
            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new CreateOSFromAgendamentoCommand { AgendamentoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AgendamentoJaTemOS_LancaExcecao()
        {
            var agendamento = new Agendamento { Id = 1, ServicoId = 5, Status = StatusAgendamento.Aprovado };
            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new CreateOSFromAgendamentoCommand { AgendamentoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemCliente_CriaNovoCliente()
        {
            var agendamento = new Agendamento
            {
                Id = 1, ClienteId = null, VeiculoId = null,
                Status = StatusAgendamento.Solicitado,
                Nome = "José Silva", Placa = "ABC1234"
            };
            var novoCliente = new Cliente { Id = 99 };
            var novoVeiculo = new Veiculo { Id = 88 };
            var servico = new Servico { Id = 100 };

            _agendRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(agendamento);
            _clienteRepoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>())).ReturnsAsync(novoCliente);
            _veiculoRepoMock.Setup(r => r.AddAsync(It.IsAny<Veiculo>())).ReturnsAsync(novoVeiculo);
            _servicoRepoMock.Setup(r => r.AddAsync(It.IsAny<Servico>())).ReturnsAsync(servico);
            _agendRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Agendamento>())).ReturnsAsync(agendamento);

            var result = await CriarHandler().Handle(new CreateOSFromAgendamentoCommand { AgendamentoId = 1 }, CancellationToken.None);

            _clienteRepoMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
            _veiculoRepoMock.Verify(r => r.AddAsync(It.IsAny<Veiculo>()), Times.Once);
            Assert.Equal(100, result.Id);
        }
    }
}
