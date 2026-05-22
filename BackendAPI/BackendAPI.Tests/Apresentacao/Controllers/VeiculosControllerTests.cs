using Aplicacao.Commands.Veiculos;
using Aplicacao.Queries.Veiculos;
using Apresentacao.Controllers;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Apresentacao.Controllers
{
    public class VeiculosControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();

        [Fact]
        public async Task Create_QuandoDuplicado_RetornaConflictComIdExistente()
        {
            var command = new CreateVeiculoCommand { ClienteId = 1, Placa = "ABC1D23" };
            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("DUPLICADO:42:placa"));

            var controller = new VeiculosController(_mediatorMock.Object);

            var resposta = await controller.Create(command);

            var conflict = Assert.IsType<ConflictObjectResult>(resposta.Result);
            Assert.Equal(42, ObterPropriedade(conflict.Value, "veiculoExistenteId"));
            Assert.Equal(true, ObterPropriedade(conflict.Value, "duplicado"));
        }

        [Fact]
        public async Task AtualizarQuilometragem_QuandoKmMenorSemForcar_RetornaBadRequestENaoAtualiza()
        {
            var veiculo = CriarVeiculo(quilometragemAtual: 10000);
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<GetVeiculoByIdQuery>(q => q.Id == 7),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(veiculo);

            var controller = new VeiculosController(_mediatorMock.Object);
            var request = new AtualizarQuilometragemRequest { Quilometragem = 9000 };

            var resposta = await controller.AtualizarQuilometragem(7, request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resposta.Result);
            Assert.Equal(10000, ObterPropriedade(badRequest.Value, "kmAtual"));
            Assert.Equal(9000, ObterPropriedade(badRequest.Value, "kmNovo"));
            Assert.Equal(true, ObterPropriedade(badRequest.Value, "exigeConfirmacao"));
            _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateVeiculoCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task AtualizarQuilometragem_QuandoForcado_AtualizaPreservandoDadosDoVeiculo()
        {
            var veiculo = CriarVeiculo(quilometragemAtual: 10000);
            var veiculoAtualizado = CriarVeiculo(quilometragemAtual: 9000);
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<GetVeiculoByIdQuery>(q => q.Id == 7),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(veiculo);
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<UpdateVeiculoCommand>(c =>
                        c.Id == 7 &&
                        c.ClienteId == veiculo.ClienteId &&
                        c.Placa == veiculo.Placa &&
                        c.QuilometragemAtual == 9000),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(veiculoAtualizado);

            var controller = new VeiculosController(_mediatorMock.Object);
            var request = new AtualizarQuilometragemRequest
            {
                Quilometragem = 9000,
                ForcarAtualizacao = true
            };

            var resposta = await controller.AtualizarQuilometragem(7, request);

            var ok = Assert.IsType<OkObjectResult>(resposta.Result);
            Assert.Same(veiculoAtualizado, ok.Value);
        }

        [Fact]
        public async Task AtualizarQuilometragem_QuandoVeiculoNaoExiste_RetornaNotFound()
        {
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<GetVeiculoByIdQuery>(q => q.Id == 7),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Veiculo?)null);

            var controller = new VeiculosController(_mediatorMock.Object);

            var resposta = await controller.AtualizarQuilometragem(
                7,
                new AtualizarQuilometragemRequest { Quilometragem = 9000 });

            Assert.IsType<NotFoundResult>(resposta.Result);
        }

        private static Veiculo CriarVeiculo(int quilometragemAtual)
        {
            return new Veiculo
            {
                Id = 7,
                ClienteId = 3,
                Placa = "ABC1D23",
                Marca = "Fiat",
                Modelo = "Uno",
                Ano = 2020,
                Cor = "Branco",
                QuilometragemAtual = quilometragemAtual,
                Observacoes = "Sem observacoes",
                Ativo = true
            };
        }

        private static object? ObterPropriedade(object? valor, string propriedade)
        {
            return valor?.GetType().GetProperty(propriedade)?.GetValue(valor);
        }
    }
}
