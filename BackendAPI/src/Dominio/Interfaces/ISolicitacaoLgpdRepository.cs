using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface ISolicitacaoLgpdRepository
    {
        Task<SolicitacaoLgpd> CriarAsync(SolicitacaoLgpd solicitacao);
        Task<IEnumerable<SolicitacaoLgpd>> ListarTodasAsync();
        Task<IEnumerable<SolicitacaoLgpd>> ListarPorUsuarioAsync(int usuarioId);
        Task<SolicitacaoLgpd?> ObterPorIdAsync(int id);
        Task<SolicitacaoLgpd> AtualizarAsync(SolicitacaoLgpd solicitacao);
    }
}
