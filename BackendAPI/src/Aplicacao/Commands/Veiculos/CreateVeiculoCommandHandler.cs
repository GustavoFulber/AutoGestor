using Aplicacao.Commands.Veiculos;
using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Veiculos
{
    public class CreateVeiculoCommandHandler : IRequestHandler<CreateVeiculoCommand, Veiculo>
    {
        private readonly IVeiculoRepository _veiculoRepository;

        public CreateVeiculoCommandHandler(IVeiculoRepository veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public async Task<Veiculo> Handle(CreateVeiculoCommand request, CancellationToken cancellationToken)
        {
            var placaNormalizada = request.Placa
                .Replace("-", "")
                .Replace(" ", "")
                .ToUpperInvariant();

            var veiculoExistente = await _veiculoRepository.GetByPlacaAsync(placaNormalizada);
            if (veiculoExistente != null)
            {
                throw new InvalidOperationException($"DUPLICADO:{veiculoExistente.Id}:Este veículo já está cadastrado para este cliente.");
            }

            var veiculo = new Veiculo
            {
                ClienteId = request.ClienteId,
                Placa = placaNormalizada,
                Marca = request.Marca,
                Modelo = request.Modelo,
                Ano = request.Ano,
                Cor = request.Cor,
                QuilometragemAtual = request.QuilometragemAtual,
                Observacoes = request.Observacoes,
                Ativo = true
            };

            return await _veiculoRepository.AddAsync(veiculo);
        }
    }
}
