using Aplicacao.Commands.Servicos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class AddItemServicoCommandHandlerTests
    {
        private readonly Mock<IItemServicoRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private AddItemServicoCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_AdicionaItemComSucesso()
        {
            var servico = new Servico
            {
                Id = 1, Status = StatusServico.Aberto,
                ItensServico = new List<ItemServico>()
            };
            var command = new AddItemServicoCommand
            {
                ServicoId = 1, Descricao = "Troca de óleo", Quantidade = 1, ValorUnitario = 150m
            };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _itemRepoMock.Setup(r => r.AddAsync(It.IsAny<ItemServico>()))
                .Callback<ItemServico>(i => i.Id = 10)
                .ReturnsAsync(new ItemServico { Id = 10 });
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Troca de óleo", result.Descricao);
            _itemRepoMock.Verify(r => r.AddAsync(It.IsAny<ItemServico>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);
            var command = new AddItemServicoCommand { ServicoId = 99 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoFinalizado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Finalizado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AddItemServicoCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = 10m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCancelado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Cancelado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AddItemServicoCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = 10m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AddItemServicoCommand { ServicoId = 1, Quantidade = 0, ValorUnitario = 10m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorNegativo_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            var command = new AddItemServicoCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = -5m };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(command, CancellationToken.None));
        }
    }

    public class DeleteItemServicoCommandHandlerTests
    {
        private readonly Mock<IItemServicoRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private DeleteItemServicoCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_DeletaItemComSucesso()
        {
            var servico = new Servico { Id = 1, ItensServico = new List<ItemServico>() };
            var item = new ItemServico { Id = 5, ServicoId = 1 };

            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);
            _itemRepoMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var handler = CriarHandler();
            var result = await handler.Handle(new DeleteItemServicoCommand { Id = 5, ServicoId = 1 }, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            _itemRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ItemServico?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new DeleteItemServicoCommand { Id = 99, ServicoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemDeOutroServico_LancaExcecao()
        {
            var item = new ItemServico { Id = 5, ServicoId = 2 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new DeleteItemServicoCommand { Id = 5, ServicoId = 1 }, CancellationToken.None));
        }
    }
}
