using RotaVest.Models;

namespace RotaVest.Repository
{
    public interface IUsuarioRepository
    {
        void Adicionar(Usuario usuario);

        Usuario? BuscarPorEmail(string email);

        Usuario? BuscarPorId(int usuarioId);

        void Atualizar(Usuario usuario);

        void Excluir(Usuario usuario);
    }
}
