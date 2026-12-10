namespace RotaVest.Models
{
    public class Conteudo
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public int DisciplinaId { get; set; }

        public Disciplina? Disciplina { get; set; }

        public ICollection<Questao> Questoes { get; set; } = new List<Questao>();
    }
}
