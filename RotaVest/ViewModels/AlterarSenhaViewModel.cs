using System.ComponentModel.DataAnnotations;

namespace RotaVest.ViewModels
{
    public class AlterarSenhaViewModel
    {
        [Required(ErrorMessage = "Informe sua senha atual.")]
        [DataType(DataType.Password)]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a nova senha.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "A nova senha deve possuir pelo menos 8 caracteres.")]
        [DataType(DataType.Password)]
        public string NovaSenha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme sua nova senha.")]
        [Compare(nameof(NovaSenha),
            ErrorMessage = "As senhas não coincidem.")]
        [DataType(DataType.Password)]
        public string ConfirmarNovaSenha { get; set; } = string.Empty;
    }
}
