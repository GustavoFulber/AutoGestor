using Aplicacao.Commands.Clientes;
using Dominio.Entities;
using Dominio.Interfaces;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class CreateClienteCommandHandlerTests
    {
        private readonly Mock<IClienteRepository> _repoMock = new();

        [Fact]
        public async Task Handle_CriaClienteComSucesso()
        {
            var command = new CreateClienteCommand { Nome = "João Silva", Telefone = "45999990000" };
            var clienteCriado = new Cliente { Id = 1, Nome = "João Silva" };

            _repoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>())).ReturnsAsync(clienteCriado);

            var handler = new CreateClienteCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(1, result.Id);
            Assert.Equal("João Silva", result.Nome);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ComCpfDuplicado_LancaExcecao()
        {
            var command = new CreateClienteCommand { CpfCnpj = "123.456.789-09" };
            var clienteExistente = new Cliente { Id = 2, CpfCnpj = "123.456.789-09" };

            _repoMock.Setup(r => r.GetByCpfCnpjAsync("123.456.789-09")).ReturnsAsync(clienteExistente);

            var handler = new CreateClienteCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SemCpf_NaoVerificaDuplicata()
        {
            var command = new CreateClienteCommand { Nome = "Maria", CpfCnpj = "" };
            var clienteCriado = new Cliente { Id = 3, Nome = "Maria" };

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>())).ReturnsAsync(clienteCriado);

            var handler = new CreateClienteCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            _repoMock.Verify(r => r.GetByCpfCnpjAsync(It.IsAny<string>()), Times.Never);
            Assert.Equal(3, result.Id);
        }

        [Fact]
        public async Task Handle_ClienteCriadoComAtivoTrue()
        {
            var command = new CreateClienteCommand { Nome = "Cliente Ativo" };
            Cliente? clientePassado = null;

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Cliente>()))
                .Callback<Cliente>(c => clientePassado = c)
                .ReturnsAsync(new Cliente { Id = 1, Nome = "Cliente Ativo", Ativo = true });

            var handler = new CreateClienteCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(clientePassado);
            Assert.True(clientePassado!.Ativo);
        }
    }

    public class UpdateClienteCommandHandlerTests
    {
        private readonly Mock<IClienteRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AtualizaClienteComSucesso()
        {
            var clienteExistente = new Cliente { Id = 1, Nome = "João", CpfCnpj = "111.111.111-11" };
            var command = new UpdateClienteCommand
            {
                Id = 1, Nome = "João Atualizado", Telefone = "45999", WhatsApp = "45999",
                CpfCnpj = "111.111.111-11", Endereco = "Rua A", Observacoes = "", Ativo = true
            };
            var clienteAtualizado = new Cliente { Id = 1, Nome = "João Atualizado" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(clienteExistente);
            _repoMock.Setup(r => r.GetByCpfCnpjAsync("111.111.111-11")).ReturnsAsync(clienteExistente);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Cliente>())).ReturnsAsync(clienteAtualizado);

            var handler = new UpdateClienteCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("João Atualizado", result.Nome);
        }

        [Fact]
        public async Task Handle_ClienteNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Cliente?)null);
            var command = new UpdateClienteCommand { Id = 99, Nome = "X", CpfCnpj = "" };

            var handler = new UpdateClienteCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_CpfDuplicadoDeOutroCliente_LancaExcecao()
        {
            var clienteAtual = new Cliente { Id = 1, CpfCnpj = "111.111.111-11" };
            var outraCliente = new Cliente { Id = 2, CpfCnpj = "222.222.222-22" };
            var command = new UpdateClienteCommand { Id = 1, CpfCnpj = "222.222.222-22", Nome = "X" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(clienteAtual);
            _repoMock.Setup(r => r.GetByCpfCnpjAsync("222.222.222-22")).ReturnsAsync(outraCliente);

            var handler = new UpdateClienteCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AtualizaUpdatedAt()
        {
            var clienteExistente = new Cliente { Id = 1, Nome = "João", CpfCnpj = "" };
            var command = new UpdateClienteCommand { Id = 1, Nome = "João", CpfCnpj = "", Ativo = true };
            Cliente? clientePassado = null;

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(clienteExistente);
            _repoMock.Setup(r => r.GetByCpfCnpjAsync(It.IsAny<string>())).ReturnsAsync((Cliente?)null);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Cliente>()))
                .Callback<Cliente>(c => clientePassado = c)
                .ReturnsAsync(clienteExistente);

            var handler = new UpdateClienteCommandHandler(_repoMock.Object);
            await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(clientePassado!.UpdatedAt);
        }
    }

    public class DeleteClienteCommandHandlerTests
    {
        private readonly Mock<IClienteRepository> _repoMock = new();

        [Fact]
        public async Task Handle_DeletaClienteComSucesso()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            var handler = new DeleteClienteCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new DeleteClienteCommand { Id = 1 }, CancellationToken.None);
            Assert.True(result);
        }

        [Fact]
        public async Task Handle_ClienteNaoExiste_RetornaFalse()
        {
            _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);
            var handler = new DeleteClienteCommandHandler(_repoMock.Object);
            var result = await handler.Handle(new DeleteClienteCommand { Id = 99 }, CancellationToken.None);
            Assert.False(result);
        }
    }
}
