using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public class CreateServicoCommandHandler : IRequestHandler<CreateServicoCommand, Servico>
    {
        private readonly IServicoRepository _servicoRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly IVeiculoRepository _veiculoRepository;

        public CreateServicoCommandHandler(
            IServicoRepository servicoRepository,
            IClienteRepository clienteRepository,
            IVeiculoRepository veiculoRepository)
        {
            _servicoRepository = servicoRepository;
            _clienteRepository = clienteRepository;
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Servico> Handle(CreateServicoCommand request, CancellationToken cancellationToken)
        {
            var cliente = await _clienteRepository.GetByIdAsync(request.ClienteId);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente não encontrado.");
            if (!cliente.Ativo)
                throw new InvalidOperationException("Não é possível criar serviço para um cliente inativo.");

            var veiculo = await _veiculoRepository.GetByIdAsync(request.VeiculoId);
            if (veiculo == null)
                throw new KeyNotFoundException("Veículo não encontrado.");
            if (!veiculo.Ativo)
                throw new InvalidOperationException("Não é possível criar serviço para um veículo inativo.");
            if (veiculo.ClienteId != request.ClienteId)
                throw new InvalidOperationException("O veículo não pertence ao cliente informado.");

            if (request.ValorMaoDeObra < 0)
                throw new InvalidOperationException("O valor de mão de obra não pode ser negativo.");
            if (request.ValorPecas < 0)
                throw new InvalidOperationException("O valor de peças não pode ser negativo.");

            var servico = new Servico
            {
                ClienteId = request.ClienteId,
                VeiculoId = request.VeiculoId,
                DataEntrada = DateTime.UtcNow,
                DescricaoProblema = request.DescricaoProblema,
                ServicosRealizados = request.ServicosRealizados,
                PecasUtilizadas = request.PecasUtilizadas,
                ValorMaoDeObra = request.ValorMaoDeObra,
                ValorPecas = request.ValorPecas,
                Status = StatusServico.Aberto,
                Observacoes = request.Observacoes
            };

            return await _servicoRepository.AddAsync(servico);
        }
    }
}
