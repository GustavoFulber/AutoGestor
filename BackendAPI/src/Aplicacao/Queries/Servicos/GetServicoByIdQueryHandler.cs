using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Queries.Servicos
{
    public class GetServicoByIdQueryHandler : IRequestHandler<GetServicoByIdQuery, Servico?>
    {
        private readonly IServicoRepository _servicoRepository;

        public GetServicoByIdQueryHandler(IServicoRepository servicoRepository)
        {
            _servicoRepository = servicoRepository;
        }

        public async Task<Servico?> Handle(GetServicoByIdQuery request, CancellationToken cancellationToken)
        {
            var servico = await _servicoRepository.GetByIdAsync(request.Id);
            if (servico != null)
            {
                servico.ValorPecas = servico.ItensPeca.Sum(i => i.Quantidade * i.ValorUnitario);
                servico.ValorMaoDeObra = servico.ItensServico.Sum(i => i.Quantidade * i.ValorUnitario);
            }
            return servico;
        }
    }
}
