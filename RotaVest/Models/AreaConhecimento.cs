namespace RotaVest.Models
{
    public class AreaConhecimento
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public ICollection<Disciplina> Disciplinas { get; set; } = new List<Disciplina>();
    }
}
