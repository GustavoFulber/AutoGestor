using Aplicacao.Commands.Clientes;
using Aplicacao.Queries.Clientes;
using Apresentacao.Controllers;
using Dominio.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BackendAPI.Tests.Apresentacao.Controllers
{
    public class ClientesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();

        [Fact]
        public async Task GetAll_EnviaQueryComFiltroERetornaOk()
        {
            var clientes = new[] { new Cliente { Id = 1, Nome = "Cliente Teste" } };
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<GetAllClientesQuery>(q => q.ApenasAtivos),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(clientes);

            var controller = new ClientesController(_mediatorMock.Object);

            var resposta = await controller.GetAll(apenasAtivos: true);

            var ok = Assert.IsType<OkObjectResult>(resposta.Result);
            Assert.Same(clientes, ok.Value);
        }

        [Fact]
        public async Task GetById_QuandoNaoExiste_RetornaNotFound()
        {
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<GetClienteByIdQuery>(q => q.Id == 99),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Cliente?)null);

            var controller = new ClientesController(_mediatorMock.Object);

            var resposta = await controller.GetById(99);

            Assert.IsType<NotFoundResult>(resposta.Result);
        }

        [Fact]
        public async Task Create_QuandoValido_RetornaCreatedAtAction()
        {
            var command = new CreateClienteCommand { Nome = "Cliente Novo" };
            var cliente = new Cliente { Id = 10, Nome = "Cliente Novo" };
            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(cliente);

            var controller = new ClientesController(_mediatorMock.Object);

            var resposta = await controller.Create(command);

            var created = Assert.IsType<CreatedAtActionResult>(resposta.Result);
            Assert.Equal(nameof(ClientesController.GetById), created.ActionName);
            Assert.Equal(10, created.RouteValues?["id"]);
            Assert.Same(cliente, created.Value);
        }

        [Fact]
        public async Task Create_QuandoCommandFalha_RetornaBadRequest()
        {
            var command = new CreateClienteCommand { CpfCnpj = "123" };
            _mediatorMock
                .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("CPF/CNPJ ja cadastrado"));

            var controller = new ClientesController(_mediatorMock.Object);

            var resposta = await controller.Create(command);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resposta.Result);
            Assert.Equal("CPF/CNPJ ja cadastrado", ObterPropriedade(badRequest.Value, "message"));
        }

        [Fact]
        public async Task Update_QuandoIdDaRotaDiferente_NaoChamaMediator()
        {
            var controller = new ClientesController(_mediatorMock.Object);
            var command = new UpdateClienteCommand { Id = 2, Nome = "Cliente" };

            var resposta = await controller.Update(1, command);

            Assert.IsType<BadRequestObjectResult>(resposta.Result);
            _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateClienteCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Delete_QuandoRepositorioRetornaFalse_RetornaNotFound()
        {
            _mediatorMock
                .Setup(m => m.Send(
                    It.Is<DeleteClienteCommand>(c => c.Id == 99),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var controller = new ClientesController(_mediatorMock.Object);

            var resposta = await controller.Delete(99);

            Assert.IsType<NotFoundResult>(resposta);
        }

        private static object? ObterPropriedade(object? valor, string propriedade)
        {
            return valor?.GetType().GetProperty(propriedade)?.GetValue(valor);
        }
    }
}
