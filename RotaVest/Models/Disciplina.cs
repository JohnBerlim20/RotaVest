namespace RotaVest.Models
{
    public class Disciplina
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public int AreaConhecimentoId { get; set; }

        public AreaConhecimento? AreaConhecimento { get; set; }

        public ICollection<Conteudo> Conteudos { get; set; } = new List<Conteudo>();
    }
}
