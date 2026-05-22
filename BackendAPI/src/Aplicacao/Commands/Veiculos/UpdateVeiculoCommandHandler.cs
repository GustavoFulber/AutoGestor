using Aplicacao.Commands.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Veiculos
{
    public class UpdateVeiculoCommandHandler : IRequestHandler<UpdateVeiculoCommand, Veiculo>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public UpdateVeiculoCommandHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Veiculo> Handle(UpdateVeiculoCommand request, CancellationToken cancellationToken)
        {
            var veiculo = await _veiculoRepository.GetByIdAsync(request.Id);
            if (veiculo == null)
            {
                throw new KeyNotFoundException("Veículo não encontrado.");
            }

            // Verificar se já existe outro veículo com mesma placa
            var veiculoExistente = await _veiculoRepository.GetByPlacaAsync(request.Placa);
            if (veiculoExistente != null && veiculoExistente.Id != request.Id)
            {
                throw new InvalidOperationException("Já existe outro veículo cadastrado com esta placa.");
            }

            veiculo.ClienteId = request.ClienteId;
            veiculo.Placa = request.Placa;
            veiculo.Marca = request.Marca;
            veiculo.Modelo = request.Modelo;
            veiculo.Ano = request.Ano;
            veiculo.Cor = request.Cor;
            veiculo.QuilometragemAtual = request.QuilometragemAtual;
            veiculo.Observacoes = request.Observacoes;
            veiculo.Ativo = request.Ativo;
            veiculo.UpdatedAt = DateTime.UtcNow;

            return await _veiculoRepository.UpdateAsync(veiculo);
        }
    }
}
