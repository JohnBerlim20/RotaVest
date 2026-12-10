using Microsoft.EntityFrameworkCore;
using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class DisciplinaRepository : IDisciplinaRepository
    {
        private readonly DatabaseContext _context;

        public DisciplinaRepository(DatabaseContext context)
        {
            _context = context;
        }

        public List<AreaConhecimento> ObterAreasComDisciplinas()
        {
            return _context.AreasConhecimento
                .Include(a => a.Disciplinas)
                .OrderBy(a => a.Id)
                .ToList();
        }
    }
}
