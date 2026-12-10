using RotaVest.Models;

namespace RotaVest.Repository
{
    public interface IDisciplinaRepository
    {
        List<AreaConhecimento> ObterAreasComDisciplinas();
    }
}
