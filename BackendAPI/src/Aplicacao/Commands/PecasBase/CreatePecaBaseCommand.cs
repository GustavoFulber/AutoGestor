using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.PecasBase;

public class CreatePecaBaseCommand : IRequest<PecaBase>
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string ObservacaoPadrao { get; set; } = string.Empty;
    public decimal ValorPadrao { get; set; }
    public string Referencia { get; set; } = string.Empty;
    public string Unidade { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}

public class CreatePecaBaseCommandHandler : IRequestHandler<CreatePecaBaseCommand, PecaBase>
{
    private readonly IPecaBaseRepository _repository;

    public CreatePecaBaseCommandHandler(IPecaBaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<PecaBase> Handle(CreatePecaBaseCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new InvalidOperationException("O nome da peça é obrigatório.");

        var existente = await _repository.GetByNomeExatoAsync(request.Nome);
        if (existente is not null)
            return existente;

        var peca = new PecaBase
        {
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao,
            ObservacaoPadrao = request.ObservacaoPadrao,
            ValorPadrao = request.ValorPadrao,
            Referencia = request.Referencia,
            Unidade = request.Unidade,
            Categoria = request.Categoria
        };

        return await _repository.AddAsync(peca);
    }
}
