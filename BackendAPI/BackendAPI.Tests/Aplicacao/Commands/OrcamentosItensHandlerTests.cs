using Aplicacao.Commands.Orcamentos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Commands
{
    public class AddItemServicoOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AdicionaItemServicoComSucesso()
        {
            var orcamento = new Orcamento
            {
                Id = 1, Status = StatusOrcamento.Rascunho,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            var itemCriado = new ItemServicoOrcamento { Id = 10, Descricao = "Troca de óleo" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.AddItemServicoAsync(It.IsAny<ItemServicoOrcamento>())).ReturnsAsync(itemCriado);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var command = new AddItemServicoOrcamentoCommand
            {
                OrcamentoId = 1, Descricao = "Troca de óleo", Quantidade = 1, ValorUnitario = 200m
            };
            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Troca de óleo", result.Descricao);
            _repoMock.Verify(r => r.AddItemServicoAsync(It.IsAny<ItemServicoOrcamento>()), Times.Once);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);
            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new AddItemServicoOrcamentoCommand { OrcamentoId = 99, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoCancelado_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemServicoOrcamentoCommand { OrcamentoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoConvertidoEmOS_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.ConvertidoEmOS };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemServicoOrcamentoCommand { OrcamentoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemServicoOrcamentoCommand { OrcamentoId = 1, Quantidade = 0 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorNegativo_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemServicoOrcamentoCommand { OrcamentoId = 1, Quantidade = 1, ValorUnitario = -5m }, CancellationToken.None));
        }
    }

    public class RemoveItemServicoOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RemoveItemComSucesso()
        {
            var item = new ItemServicoOrcamento { Id = 5 };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento> { item },
                ItensPeca = new List<ItemPecaOrcamento>()
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.DeleteItemServicoAsync(5)).ReturnsAsync(true);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var handler = new RemoveItemServicoOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(
                new RemoveItemServicoOrcamentoCommand { OrcamentoId = 1, ItemId = 5 }, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            _repoMock.Verify(r => r.DeleteItemServicoAsync(5), Times.Once);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);
            var handler = new RemoveItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new RemoveItemServicoOrcamentoCommand { OrcamentoId = 99, ItemId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new RemoveItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new RemoveItemServicoOrcamentoCommand { OrcamentoId = 1, ItemId = 99 }, CancellationToken.None));
        }
    }

    public class AddItemPecaOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AdicionaItemPecaComSucesso()
        {
            var orcamento = new Orcamento
            {
                Id = 1, Status = StatusOrcamento.Rascunho,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            var itemCriado = new ItemPecaOrcamento { Id = 7, Descricao = "Filtro de óleo" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.AddItemPecaAsync(It.IsAny<ItemPecaOrcamento>())).ReturnsAsync(itemCriado);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var command = new AddItemPecaOrcamentoCommand
            {
                OrcamentoId = 1, Descricao = "Filtro de óleo", Quantidade = 2, ValorUnitario = 50m
            };
            var handler = new AddItemPecaOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Filtro de óleo", result.Descricao);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);
            var handler = new AddItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new AddItemPecaOrcamentoCommand { OrcamentoId = 99, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoCancelado_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Cancelado };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemPecaOrcamentoCommand { OrcamentoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new AddItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new AddItemPecaOrcamentoCommand { OrcamentoId = 1, Quantidade = 0 }, CancellationToken.None));
        }
    }

    public class RemoveItemPecaOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_RemoveItemPecaComSucesso()
        {
            var item = new ItemPecaOrcamento { Id = 3 };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento> { item }
            };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.DeleteItemPecaAsync(3)).ReturnsAsync(true);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var handler = new RemoveItemPecaOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(
                new RemoveItemPecaOrcamentoCommand { OrcamentoId = 1, ItemId = 3 }, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new RemoveItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new RemoveItemPecaOrcamentoCommand { OrcamentoId = 1, ItemId = 99 }, CancellationToken.None));
        }
    }

    public class UpdateItemServicoOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AtualizaItemComSucesso()
        {
            var item = new ItemServicoOrcamento { Id = 5, Descricao = "Antigo" };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento> { item },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            var itemAtualizado = new ItemServicoOrcamento { Id = 5, Descricao = "Novo" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.UpdateItemServicoAsync(It.IsAny<ItemServicoOrcamento>())).ReturnsAsync(itemAtualizado);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var command = new UpdateItemServicoOrcamentoCommand
            {
                Id = 5, OrcamentoId = 1, Descricao = "Novo", Quantidade = 2, ValorUnitario = 100m
            };
            var handler = new UpdateItemServicoOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Novo", result.Descricao);
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);
            var handler = new UpdateItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new UpdateItemServicoOrcamentoCommand { OrcamentoId = 99, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new UpdateItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new UpdateItemServicoOrcamentoCommand { Id = 99, OrcamentoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var item = new ItemServicoOrcamento { Id = 5 };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento> { item },
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new UpdateItemServicoOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new UpdateItemServicoOrcamentoCommand { Id = 5, OrcamentoId = 1, Quantidade = 0 }, CancellationToken.None));
        }
    }

    public class UpdateItemPecaOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _repoMock = new();

        [Fact]
        public async Task Handle_AtualizaItemPecaComSucesso()
        {
            var item = new ItemPecaOrcamento { Id = 3, Descricao = "Filtro antigo" };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento> { item }
            };
            var itemAtualizado = new ItemPecaOrcamento { Id = 3, Descricao = "Filtro novo" };

            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _repoMock.Setup(r => r.UpdateItemPecaAsync(It.IsAny<ItemPecaOrcamento>())).ReturnsAsync(itemAtualizado);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var command = new UpdateItemPecaOrcamentoCommand
            {
                Id = 3, OrcamentoId = 1, Descricao = "Filtro novo", Quantidade = 1, ValorUnitario = 80m
            };
            var handler = new UpdateItemPecaOrcamentoCommandHandler(_repoMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("Filtro novo", result.Descricao);
        }

        [Fact]
        public async Task Handle_ItemNaoEncontrado_LancaExcecao()
        {
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento>()
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new UpdateItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new UpdateItemPecaOrcamentoCommand { Id = 99, OrcamentoId = 1, Quantidade = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_QuantidadeZero_LancaExcecao()
        {
            var item = new ItemPecaOrcamento { Id = 3 };
            var orcamento = new Orcamento
            {
                Id = 1,
                ItensServico = new List<ItemServicoOrcamento>(),
                ItensPeca = new List<ItemPecaOrcamento> { item }
            };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            var handler = new UpdateItemPecaOrcamentoCommandHandler(_repoMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new UpdateItemPecaOrcamentoCommand { Id = 3, OrcamentoId = 1, Quantidade = 0 }, CancellationToken.None));
        }
    }

    public class UpdateOrcamentoCommandHandlerTests
    {
        private readonly Mock<IOrcamentoRepository> _orcRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IVeiculoRepository> _veiculoRepoMock = new();

        private UpdateOrcamentoCommandHandler CriarHandler() =>
            new(_orcRepoMock.Object, _clienteRepoMock.Object, _veiculoRepoMock.Object);

        [Fact]
        public async Task Handle_AtualizaSemClienteIdNemVeiculoId()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            var orcAtualizado = new Orcamento { Id = 1, NomeCliente = "Teste Direto" };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcAtualizado);

            var command = new UpdateOrcamentoCommand
            {
                Id = 1, NomeCliente = "Teste Direto", DataValidade = DateTime.UtcNow.AddDays(30)
            };
            var result = await CriarHandler().Handle(command, CancellationToken.None);

            Assert.Equal("Teste Direto", result.NomeCliente);
        }

        [Fact]
        public async Task Handle_ComClienteId_BuscaClienteEPopula()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            var cliente = new Cliente { Id = 5, Nome = "Maria", CpfCnpj = "111", Telefone = "45999", WhatsApp = "45888" };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _clienteRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(cliente);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            var command = new UpdateOrcamentoCommand { Id = 1, ClienteId = 5 };
            await CriarHandler().Handle(command, CancellationToken.None);

            _clienteRepoMock.Verify(r => r.GetByIdAsync(5), Times.Once);
        }

        [Fact]
        public async Task Handle_ClienteIdInvalido_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.Rascunho };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _clienteRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Cliente?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new UpdateOrcamentoCommand { Id = 1, ClienteId = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoConvertidoEmOS_LancaExcecao()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.ConvertidoEmOS };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CriarHandler().Handle(new UpdateOrcamentoCommand { Id = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrcamentoNaoEncontrado_LancaExcecao()
        {
            _orcRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Orcamento?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                CriarHandler().Handle(new UpdateOrcamentoCommand { Id = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ComVeiculoId_BuscaVeiculoEPopula()
        {
            var orcamento = new Orcamento { Id = 1, Status = StatusOrcamento.AguardandoAprovacao };
            var veiculo = new Veiculo { Id = 10, Placa = "XYZ9999", Marca = "Honda", Modelo = "Civic", Ano = 2020 };
            _orcRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(orcamento);
            _veiculoRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(veiculo);
            _orcRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Orcamento>())).ReturnsAsync(orcamento);

            await CriarHandler().Handle(new UpdateOrcamentoCommand { Id = 1, VeiculoId = 10 }, CancellationToken.None);

            _veiculoRepoMock.Verify(r => r.GetByIdAsync(10), Times.Once);
        }
    }
}
