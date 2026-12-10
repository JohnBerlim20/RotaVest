using System.ComponentModel.DataAnnotations;

namespace RotaVest.ViewModels
{
    public class EditarPerfilViewModel
    {
        [Required(ErrorMessage = "Informe seu nome.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;
    }
}
