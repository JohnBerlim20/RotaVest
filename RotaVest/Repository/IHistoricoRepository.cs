using RotaVest.Models;

namespace RotaVest.Repository
{
    public interface IHistoricoRepository
    {
        List<Tentativa> ObterPorUsuario(int usuarioId);
    }
}
