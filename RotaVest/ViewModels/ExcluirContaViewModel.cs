using System.ComponentModel.DataAnnotations;

namespace RotaVest.ViewModels
{
    public class ExcluirContaViewModel
    {
        [Required(ErrorMessage = "Informe sua senha atual.")]
        [DataType(DataType.Password)]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite EXCLUIR para confirmar.")]
        [RegularExpression("^EXCLUIR$",
            ErrorMessage = "Digite exatamente EXCLUIR para confirmar.")]
        public string Confirmacao { get; set; } = string.Empty;
    }
}
