using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.TiposServico;

public class CreateTipoServicoCommand : IRequest<TipoServico>
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string ObservacaoPadrao { get; set; } = string.Empty;
    public decimal ValorPadrao { get; set; }
    public string TempoEstimado { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}

public class CreateTipoServicoCommandHandler : IRequestHandler<CreateTipoServicoCommand, TipoServico>
{
    private readonly ITipoServicoRepository _repository;

    public CreateTipoServicoCommandHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<TipoServico> Handle(CreateTipoServicoCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new InvalidOperationException("O nome do tipo de serviço é obrigatório.");

        var existente = await _repository.GetByNomeExatoAsync(request.Nome);
        if (existente is not null)
            return existente;

        var tipo = new TipoServico
        {
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao,
            ObservacaoPadrao = request.ObservacaoPadrao,
            ValorPadrao = request.ValorPadrao,
            TempoEstimado = request.TempoEstimado,
            Categoria = request.Categoria
        };

        return await _repository.AddAsync(tipo);
    }
}
