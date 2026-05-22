using Dominio.Entities;
using Dominio.Interfaces;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class EmpresaConfiguracaoRepository : IEmpresaConfiguracaoRepository
{
    private readonly AppDbContext _context;

    public EmpresaConfiguracaoRepository(AppDbContext context) => _context = context;

    public async Task<EmpresaConfiguracao?> GetAsync() =>
        await _context.EmpresaConfiguracoes.OrderBy(e => e.Id).FirstOrDefaultAsync();

    public async Task<EmpresaConfiguracao> SaveAsync(EmpresaConfiguracao config)
    {
        var existing = await _context.EmpresaConfiguracoes.OrderBy(e => e.Id).FirstOrDefaultAsync();
        if (existing == null)
        {
            _context.EmpresaConfiguracoes.Add(config);
        }
        else
        {
            existing.NomeEmpresa = config.NomeEmpresa;
            existing.NomeCurto = config.NomeCurto;
            existing.Slogan = config.Slogan;
            existing.CorPrimaria = config.CorPrimaria;
            existing.CorSecundaria = config.CorSecundaria;
            existing.CorTexto = config.CorTexto;
            existing.LogoUrl = config.LogoUrl;
            existing.Telefone = config.Telefone;
            existing.WhatsApp = config.WhatsApp;
            existing.Email = config.Email;
            existing.Endereco = config.Endereco;
            existing.HorarioFuncionamento = config.HorarioFuncionamento;
            existing.UpdatedAt = DateTime.UtcNow;
            config = existing;
        }

        await _context.SaveChangesAsync();
        return config;
    }
}
