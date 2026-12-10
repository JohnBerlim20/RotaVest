using RotaVest.ViewModels;

namespace RotaVest.Repository
{
    public interface IDashboardRepository
    {
        DashboardViewModel ObterIndicadores(int usuarioId);
    }
}
