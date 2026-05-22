using Dominio.Entities;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public record AtualizarStatusServicoCommand : IRequest<Servico>
    {
        public int Id { get; init; }
        public StatusServico NovoStatus { get; init; }
    }
}
