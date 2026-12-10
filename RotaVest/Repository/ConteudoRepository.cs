using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class ConteudoRepository : IConteudoRepository
    {
        private readonly DatabaseContext _context;

        public ConteudoRepository(DatabaseContext context)
        {
            _context = context;
        }

        public List<Conteudo> ObterPorDisciplina(int disciplinaId)
        {
            return _context.Conteudos
                .Where(c => c.DisciplinaId == disciplinaId)
                .OrderBy(c => c.Nome)
                .ToList();
        }
    }
}
