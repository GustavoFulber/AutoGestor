using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.TiposServico;

public class UpdateTipoServicoCommand : IRequest<TipoServico>
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string ObservacaoPadrao { get; set; } = string.Empty;
    public decimal ValorPadrao { get; set; }
    public string TempoEstimado { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}

public class UpdateTipoServicoCommandHandler : IRequestHandler<UpdateTipoServicoCommand, TipoServico>
{
    private readonly ITipoServicoRepository _repository;

    public UpdateTipoServicoCommandHandler(ITipoServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<TipoServico> Handle(UpdateTipoServicoCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new InvalidOperationException("O nome do tipo de serviço é obrigatório.");

        var tipo = await _repository.GetByIdAsync(request.Id)
            ?? throw new InvalidOperationException("Tipo de serviço não encontrado.");

        tipo.Nome = request.Nome.Trim();
        tipo.Descricao = request.Descricao;
        tipo.ObservacaoPadrao = request.ObservacaoPadrao;
        tipo.ValorPadrao = request.ValorPadrao;
        tipo.TempoEstimado = request.TempoEstimado;
        tipo.Categoria = request.Categoria;

        return await _repository.UpdateAsync(tipo);
    }
}
