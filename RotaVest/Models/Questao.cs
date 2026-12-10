namespace RotaVest.Models
{
    public class Questao
    {
        public int Id { get; set; }

        public string Enunciado { get; set; } = string.Empty;

        public string Explicacao { get; set; } = string.Empty;

        public string Dificuldade { get; set; } = string.Empty;

        public int? Ano { get; set; }

        public string? Vestibular { get; set; }

        public int ConteudoId { get; set; }

        public Conteudo? Conteudo { get; set; }

        public ICollection<Alternativa> Alternativas { get; set; } = new List<Alternativa>();

        public ICollection<Tentativa> Tentativas { get; set; } = new List<Tentativa>();
    }
}
