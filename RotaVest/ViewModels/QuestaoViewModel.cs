namespace RotaVest.ViewModels
{
    public class QuestaoViewModel
    {
        public int Id { get; set; }

        public string Enunciado { get; set; } = string.Empty;

        public string Dificuldade { get; set; } = string.Empty;

        public int? Ano { get; set; }

        public string? Vestibular { get; set; }

        public List<AlternativaViewModel> Alternativas { get; set; } = new();
    }
}
