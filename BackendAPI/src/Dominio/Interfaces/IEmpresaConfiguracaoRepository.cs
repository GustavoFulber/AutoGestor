using Dominio.Entities;

namespace Dominio.Interfaces;

public interface IEmpresaConfiguracaoRepository
{
    Task<EmpresaConfiguracao?> GetAsync();
    Task<EmpresaConfiguracao> SaveAsync(EmpresaConfiguracao config);
}
