using RotaVest.Models;

namespace RotaVest.Repository
{
    public interface IConteudoRepository
    {
        List<Conteudo> ObterPorDisciplina(int disciplinaId);
    }
}
