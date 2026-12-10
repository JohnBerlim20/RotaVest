namespace RotaVest.ViewModels
{
    public class DashboardViewModel
    {
        public string NomeUsuario { get; set; } = string.Empty;

        public int TotalTentativas { get; set; }

        public int Acertos { get; set; }

        public int Erros { get; set; }

        public double TaxaAcerto { get; set; }

        public List<DesempenhoDisciplinaViewModel> DesempenhoPorDisciplina { get; set; } = new();

        public List<EvolucaoDiariaViewModel> EvolucaoSemanal { get; set; } = new();
    }
}
