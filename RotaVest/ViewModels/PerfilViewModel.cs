namespace RotaVest.ViewModels
{
    public class PerfilViewModel
    {
        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }

        public EditarPerfilViewModel Edicao { get; set; } = new();

        public AlterarSenhaViewModel AlteracaoSenha { get; set; } = new();

        public ExcluirContaViewModel ExclusaoConta { get; set; } = new();
    }
}
