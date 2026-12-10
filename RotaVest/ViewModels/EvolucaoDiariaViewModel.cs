namespace RotaVest.ViewModels
{
    public class EvolucaoDiariaViewModel
    {
        public DateTime Data { get; set; }

        public int TotalTentativas { get; set; }

        public int Acertos { get; set; }

        public int Erros { get; set; }

        public double TaxaAcerto { get; set; }
    }
}
