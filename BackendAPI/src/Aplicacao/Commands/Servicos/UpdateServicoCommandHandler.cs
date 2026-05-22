using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Servicos
{
    public class UpdateServicoCommandHandler : IRequestHandler<UpdateServicoCommand, Servico>
    {
        private readonly IServicoRepository _servicoRepository;
        private readonly IVeiculoRepository _veiculoRepository;

        public UpdateServicoCommandHandler(
            IServicoRepository servicoRepository,
            IVeiculoRepository veiculoRepository)
        {
            _servicoRepository = servicoRepository;
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Servico> Handle(UpdateServicoCommand request, CancellationToken cancellationToken)
        {
            var servico = await _servicoRepository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException("Serviço não encontrado.");

            if (servico.Status == StatusServico.Cancelado)
                throw new InvalidOperationException("Não é possível editar um serviço cancelado.");

            if (request.ValorMaoDeObra < 0)
                throw new InvalidOperationException("O valor de mão de obra não pode ser negativo.");
            if (request.ValorPecas < 0)
                throw new InvalidOperationException("O valor de peças não pode ser negativo.");

            servico.DescricaoProblema = request.DescricaoProblema;
            servico.ServicosRealizados = request.ServicosRealizados;
            servico.PecasUtilizadas = request.PecasUtilizadas;
            servico.ValorMaoDeObra = request.ValorMaoDeObra;
            servico.ValorPecas = request.ValorPecas;
            servico.Status = request.Status;
            servico.Observacoes = request.Observacoes;
            servico.ObservacoesCliente = request.ObservacoesCliente;
            servico.UpdatedAt = DateTime.UtcNow;

            if (request.Quilometragem.HasValue)
                servico.Quilometragem = request.Quilometragem;

            if (request.Status == StatusServico.Finalizado && servico.DataConclusao == null)
                servico.DataConclusao = request.DataConclusao ?? DateTime.UtcNow;

            await _servicoRepository.UpdateAsync(servico);

            if (request.Quilometragem.HasValue && request.Quilometragem.Value > 0)
            {
                var veiculo = await _veiculoRepository.GetByIdAsync(servico.VeiculoId);
                if (veiculo != null && request.Quilometragem.Value > veiculo.QuilometragemAtual)
                {
                    veiculo.QuilometragemAtual = request.Quilometragem.Value;
                    veiculo.UpdatedAt = DateTime.UtcNow;
                    await _veiculoRepository.UpdateAsync(veiculo);
                }
            }

            return await _servicoRepository.GetByIdAsync(servico.Id) ?? servico;
        }
    }
}
