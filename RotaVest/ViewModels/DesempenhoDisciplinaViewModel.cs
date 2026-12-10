namespace RotaVest.ViewModels
{
    public class DesempenhoDisciplinaViewModel
    {
        public string NomeDisciplina { get; set; } = string.Empty;

        public int TotalTentativas { get; set; }

        public int Acertos { get; set; }

        public int Erros { get; set; }

        public double TaxaAcerto { get; set; }
    }
}
