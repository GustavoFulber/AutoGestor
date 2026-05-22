using Aplicacao.Commands.Servicos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class AddItemPecaCommandHandlerTests
    {
        private readonly Mock<IItemPecaRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private AddItemPecaCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_AdicionaItemPecaComSucesso()
        {
            var servico = new Servico
            {
                Id = 1, Status = StatusServico.Aberto,
                ItensPeca = new List<ItemPeca>()
            };
            var command = new AddItemPecaCommand
            {
                ServicoId = 1, Descricao = "Filtro de óleo", Quantidade = 1, ValorUnitario = 80m
            };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _itemRepoMock.Setup(r => r.AddAsync(It.IsAny<ItemPeca>())).ReturnsAsync(new ItemPeca { Id = 5 });
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Filtro de óleo", result.Descricao);
            _itemRepoMock.Verify(r => r.AddAsync(It.IsAny<ItemPeca>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new AddItemPecaCommand { ServicoId = 99, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoFinalizado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Finalizado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new AddItemPecaCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = 10m }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ServicoCancelado_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Cancelado };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new AddItemPecaCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = 10m }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new AddItemPecaCommand { ServicoId = 1, Quantidade = 0, ValorUnitario = 10m }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorNegativo_LancaExcecao()
        {
            var servico = new Servico { Id = 1, Status = StatusServico.Aberto };
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new AddItemPecaCommand { ServicoId = 1, Quantidade = 1, ValorUnitario = -10m }, CancellationToken.None));
        }
    }

    public class DeleteItemPecaCommandHandlerTests
    {
        private readonly Mock<IItemPecaRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private DeleteItemPecaCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_DeletaItemPecaComSucesso()
        {
            var item = new ItemPeca { Id = 5, ServicoId = 1 };
            var servico = new Servico { Id = 1, ItensPeca = new List<ItemPeca>() };

            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);
            _itemRepoMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var result = await CriarHandler().Handle(
                new DeleteItemPecaCommand { Id = 5, ServicoId = 1 }, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            _itemRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ItemPeca?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new DeleteItemPecaCommand { Id = 99, ServicoId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemDeOutroServico_LancaExcecao()
        {
            var item = new ItemPeca { Id = 5, ServicoId = 2 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new DeleteItemPecaCommand { Id = 5, ServicoId = 1 }, CancellationToken.None));
        }
    }

    public class UpdateItemServicoCommandHandlerTests
    {
        private readonly Mock<IItemServicoRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private UpdateItemServicoCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_AtualizaItemServicoComSucesso()
        {
            var item = new ItemServico { Id = 5, ServicoId = 1, Descricao = "Antigo" };
            var servico = new Servico { Id = 1, ItensServico = new List<ItemServico> { item } };

            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);
            _itemRepoMock.Setup(r => r.UpdateAsync(It.IsAny<ItemServico>())).ReturnsAsync(item);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new UpdateItemServicoCommand
            {
                Id = 5, ServicoId = 1, Descricao = "Novo", Quantidade = 2, ValorUnitario = 100m
            };
            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Novo", result.Descricao);
            _itemRepoMock.Verify(r => r.UpdateAsync(It.IsAny<ItemServico>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            _itemRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ItemServico?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new UpdateItemServicoCommand { Id = 99, ServicoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemDeOutroServico_LancaExcecao()
        {
            var item = new ItemServico { Id = 5, ServicoId = 2 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateItemServicoCommand { Id = 5, ServicoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var item = new ItemServico { Id = 5, ServicoId = 1 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateItemServicoCommand { Id = 5, ServicoId = 1, Quantidade = 0 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorNegativo_LancaExcecao()
        {
            var item = new ItemServico { Id = 5, ServicoId = 1 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateItemServicoCommand { Id = 5, ServicoId = 1, Quantidade = 1, ValorUnitario = -5m }, CancellationToken.None));
        }
    }

    public class UpdateItemPecaCommandHandlerTests
    {
        private readonly Mock<IItemPecaRepository> _itemRepoMock = new();
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();

        private UpdateItemPecaCommandHandler CriarHandler() =>
            new(_itemRepoMock.Object, _servicoRepoMock.Object);

        [Fact]
        public async Task Handle_AtualizaItemPecaComSucesso()
        {
            var item = new ItemPeca { Id = 3, ServicoId = 1, Descricao = "Filtro antigo" };
            var servico = new Servico { Id = 1, ItensPeca = new List<ItemPeca> { item } };

            _itemRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);
            _itemRepoMock.Setup(r => r.UpdateAsync(It.IsAny<ItemPeca>())).ReturnsAsync(item);
            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _servicoRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Servico>())).ReturnsAsync(servico);

            var command = new UpdateItemPecaCommand
            {
                Id = 3, ServicoId = 1, Descricao = "Filtro novo", Quantidade = 2, ValorUnitario = 60m
            };
            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Filtro novo", result.Descricao);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            _itemRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ItemPeca?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new UpdateItemPecaCommand { Id = 99, ServicoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemDeOutroServico_LancaExcecao()
        {
            var item = new ItemPeca { Id = 3, ServicoId = 2 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateItemPecaCommand { Id = 3, ServicoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var item = new ItemPeca { Id = 3, ServicoId = 1 };
            _itemRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateItemPecaCommand { Id = 3, ServicoId = 1, Quantidade = 0 }, CancellationToken.None));
        }
    }
}
