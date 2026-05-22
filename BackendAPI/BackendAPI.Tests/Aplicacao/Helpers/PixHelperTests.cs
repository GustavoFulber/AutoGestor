using Aplicacao.Commands.Pix;
using Aplicacao.Helpers;
using Aplicacao.Settings;
using Dominio.Entities;
using Dominio.Interfaces;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Aplicacao.Helpers
{
    public class PixHelperTests
    {
        [Fact]
        public void GerarPayload_RetornaStringValida()
        {
            var resultado = PixHelper.GerarPayload(
                "11999999999", "AutoGestor", "Curitiba", 150.00m, "SERV001", "Revisão geral");

            Assert.NotEmpty(resultado);
            Assert.StartsWith("000201", resultado);
        }

        [Fact]
        public void GerarPayload_SemDescricao_RetornaStringValida()
        {
            var resultado = PixHelper.GerarPayload(
                "11999999999", "AutoGestor", "Curitiba", 50.00m, "SERV002");

            Assert.NotEmpty(resultado);
        }

        [Fact]
        public void GerarPayload_ChaveVazia_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() =>
                PixHelper.GerarPayload("", "AutoGestor", "Curitiba", 100m, "TX001"));
        }

        [Fact]
        public void GerarPayload_NomeVazio_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() =>
                PixHelper.GerarPayload("11999999999", "", "Curitiba", 100m, "TX001"));
        }

        [Fact]
        public void GerarPayload_CidadeVazia_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() =>
                PixHelper.GerarPayload("11999999999", "AutoGestor", "", 100m, "TX001"));
        }

        [Fact]
        public void GerarPayload_ValorZero_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() =>
                PixHelper.GerarPayload("11999999999", "AutoGestor", "Curitiba", 0m, "TX001"));
        }

        [Fact]
        public void GerarPayload_TextoComAcentos_SanitizaCorretamente()
        {
            var resultado = PixHelper.GerarPayload(
                "pix@autogestor.local", "AutoGestor Oficinas", "São Paulo", 200m, "TX002", "Serviço de manutenção");

            Assert.NotEmpty(resultado);
        }

        [Fact]
        public void GerarPayload_CRCValido_TerminaComQuatroHex()
        {
            var resultado = PixHelper.GerarPayload(
                "11999999999", "AutoGestor", "Curitiba", 99.99m, "SERV003");

            Assert.Matches(@"[0-9A-F]{4}$", resultado);
        }
    }

    public class GerarPixCommandHandlerTests
    {
        private readonly Mock<IServicoRepository> _servicoRepoMock = new();
        private readonly Mock<IClienteRepository> _clienteRepoMock = new();
        private readonly Mock<IMovimentacaoFinanceiraRepository> _movRepoMock = new();

        private GerarPixCommandHandler CriarHandler(string chavePix = "11999999999") =>
            new(_servicoRepoMock.Object, _clienteRepoMock.Object, _movRepoMock.Object,
                Options.Create(new PixSettings
                {
                    ChavePix = chavePix,
                    NomeRecebedor = "AutoGestor",
                    CidadeRecebedor = "Curitiba"
                }));

        [Fact]
        public async Task Handle_ChavePixNaoConfigurada_LancaExcecao()
        {
            var handler = CriarHandler("");
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new GerarPixCommand { Valor = 100m, Origem = "SERVICO", OrigemId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ValorZero_LancaExcecao()
        {
            var handler = CriarHandler();
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new GerarPixCommand { Valor = 0m, Origem = "SERVICO", OrigemId = 1 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrigemServico_GeraPixComDadosDoCliente()
        {
            var servico = new Servico { Id = 1, ClienteId = 5 };
            var cliente = new Cliente { Id = 5, WhatsApp = "45999999999" };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _clienteRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(cliente);

            var handler = CriarHandler();
            var result = await handler.Handle(
                new GerarPixCommand { Valor = 500m, Origem = "SERVICO", OrigemId = 1 }, CancellationToken.None);

            Assert.NotEmpty(result.PixCopiaECola);
            Assert.Equal("45999999999", result.WhatsAppCliente);
            Assert.Equal("SERV1", result.Txid);
        }

        [Fact]
        public async Task Handle_OrigemServicoNaoEncontrado_LancaExcecao()
        {
            _servicoRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Servico?)null);

            var handler = CriarHandler();
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new GerarPixCommand { Valor = 100m, Origem = "SERVICO", OrigemId = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrigemMovimentacao_GeraPixComTxidFin()
        {
            var movimentacao = new MovimentacaoFinanceira { Id = 3, Descricao = "Pagamento OS" };
            _movRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(movimentacao);

            var handler = CriarHandler();
            var result = await handler.Handle(
                new GerarPixCommand { Valor = 250m, Origem = "MOVIMENTACAO", OrigemId = 3 }, CancellationToken.None);

            Assert.Equal("FIN3", result.Txid);
            Assert.Equal("Pagamento OS", result.Descricao);
        }

        [Fact]
        public async Task Handle_OrigemMovimentacaoNaoEncontrada_LancaExcecao()
        {
            _movRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((MovimentacaoFinanceira?)null);

            var handler = CriarHandler();
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                handler.Handle(new GerarPixCommand { Valor = 100m, Origem = "MOVIMENTACAO", OrigemId = 99 }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_OrigemDesconhecida_GeraPixComTxidGenerico()
        {
            var handler = CriarHandler();
            var result = await handler.Handle(
                new GerarPixCommand { Valor = 75m, Origem = "OUTRO", Descricao = "Cobrança avulsa" }, CancellationToken.None);

            Assert.StartsWith("AG", result.Txid);
            Assert.Equal("Cobrança avulsa", result.Descricao);
        }

        [Fact]
        public async Task Handle_ClienteSemWhatsApp_UsaTelefone()
        {
            var servico = new Servico { Id = 1, ClienteId = 5 };
            var cliente = new Cliente { Id = 5, WhatsApp = string.Empty, Telefone = "45888888888" };

            _servicoRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(servico);
            _clienteRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(cliente);

            var handler = CriarHandler();
            var result = await handler.Handle(
                new GerarPixCommand { Valor = 100m, Origem = "SERVICO", OrigemId = 1 }, CancellationToken.None);

            Assert.Equal("45888888888", result.WhatsAppCliente);
        }
    }
}
