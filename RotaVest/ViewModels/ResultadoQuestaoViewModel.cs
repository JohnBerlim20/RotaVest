namespace RotaVest.ViewModels
{
    public class ResultadoQuestaoViewModel
    {
        public int QuestaoId { get; set; }

        public string Enunciado { get; set; } = string.Empty;

        public bool Acertou { get; set; }

        public string AlternativaSelecionada { get; set; } = string.Empty;

        public string AlternativaCorreta { get; set; } = string.Empty;

        public string Explicacao { get; set; } = string.Empty;
    }
}
