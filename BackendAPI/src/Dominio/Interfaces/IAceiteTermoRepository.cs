using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface IAceiteTermoRepository
    {
        Task<AceiteTermo?> ObterUltimoAceitePorUsuarioAsync(int usuarioId);
        Task<AceiteTermo> RegistrarAceiteAsync(AceiteTermo aceite);
    }
}
