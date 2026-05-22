using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.PecasBase;

public class UpdatePecaBaseCommand : IRequest<PecaBase>
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string ObservacaoPadrao { get; set; } = string.Empty;
    public decimal ValorPadrao { get; set; }
    public string Referencia { get; set; } = string.Empty;
    public string Unidade { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}

public class UpdatePecaBaseCommandHandler : IRequestHandler<UpdatePecaBaseCommand, PecaBase>
{
    private readonly IPecaBaseRepository _repository;

    public UpdatePecaBaseCommandHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<PecaBase> Handle(UpdatePecaBaseCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new InvalidOperationException("O nome da peça é obrigatório.");

        var peca = await _repository.GetByIdAsync(request.Id)
            ?? throw new InvalidOperationException("Peça não encontrada.");

        peca.Nome = request.Nome.Trim();
        peca.Descricao = request.Descricao;
        peca.ObservacaoPadrao = request.ObservacaoPadrao;
        peca.ValorPadrao = request.ValorPadrao;
        peca.Referencia = request.Referencia;
        peca.Unidade = request.Unidade;
        peca.Categoria = request.Categoria;

        return await _repository.UpdateAsync(peca);
    }
}
