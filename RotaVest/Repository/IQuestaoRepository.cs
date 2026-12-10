using RotaVest.Models;

namespace RotaVest.Repository
{
    public interface IQuestaoRepository
    {
        List<Questao> ObterPorConteudo(int conteudoId);

        Questao? BuscarPorId(int questaoId);
    }
}
