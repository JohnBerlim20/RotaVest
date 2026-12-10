using System.ComponentModel.DataAnnotations;

namespace RotaVest.ViewModels
{
    public class ResponderQuestaoViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Questão inválida.")]
        public int QuestaoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma alternativa.")]
        public int AlternativaId { get; set; }
    }
}
