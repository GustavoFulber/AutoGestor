using Dominio.Entities;
using Dominio.Interfaces;
using MediatR;

namespace Aplicacao.Commands.Empresa;

public class SaveEmpresaConfiguracaoCommand : IRequest<EmpresaConfiguracao>
{
    public string NomeEmpresa { get; set; } = string.Empty;
    public string NomeCurto { get; set; } = string.Empty;
    public string Slogan { get; set; } = string.Empty;
    public string CorPrimaria { get; set; } = "#0f766e";
    public string CorSecundaria { get; set; } = "#000000";
    public string CorTexto { get; set; } = "#ffffff";
    public string LogoUrl { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string HorarioFuncionamento { get; set; } = string.Empty;
}

public class SaveEmpresaConfiguracaoCommandHandler : IRequestHandler<SaveEmpresaConfiguracaoCommand, EmpresaConfiguracao>
{
    private readonly IEmpresaConfiguracaoRepository _repo;

    public SaveEmpresaConfiguracaoCommandHandler(IEmpresaConfiguracaoRepository repo) => _repo = repo;

    public async Task<EmpresaConfiguracao> Handle(SaveEmpresaConfiguracaoCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NomeEmpresa))
            throw new InvalidOperationException("O nome da empresa é obrigatório.");

        var config = new EmpresaConfiguracao
        {
            NomeEmpresa = request.NomeEmpresa,
            NomeCurto = request.NomeCurto,
            Slogan = request.Slogan,
            CorPrimaria = string.IsNullOrWhiteSpace(request.CorPrimaria) ? "#0f766e" : request.CorPrimaria,
            CorSecundaria = string.IsNullOrWhiteSpace(request.CorSecundaria) ? "#000000" : request.CorSecundaria,
            CorTexto = string.IsNullOrWhiteSpace(request.CorTexto) ? "#ffffff" : request.CorTexto,
            LogoUrl = request.LogoUrl,
            Telefone = request.Telefone,
            WhatsApp = request.WhatsApp,
            Email = request.Email,
            Endereco = request.Endereco,
            HorarioFuncionamento = request.HorarioFuncionamento,
            UpdatedAt = DateTime.UtcNow
        };

        return await _repo.SaveAsync(config);
    }
}
