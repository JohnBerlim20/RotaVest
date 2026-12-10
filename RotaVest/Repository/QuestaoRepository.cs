using Microsoft.EntityFrameworkCore;
using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class QuestaoRepository : IQuestaoRepository
    {
        private readonly DatabaseContext _context;

        public QuestaoRepository(DatabaseContext context)
        {
            _context = context;
        }

        public List<Questao> ObterPorConteudo(int conteudoId)
        {
            return _context.Questoes
                .Where(q => q.ConteudoId == conteudoId)
                .Include(q => q.Alternativas)
                .OrderBy(q => q.Id)
                .ToList();
        }

        public Questao? BuscarPorId(int questaoId)
        {
            return _context.Questoes
                .Include(q => q.Alternativas)
                .FirstOrDefault(q => q.Id == questaoId);
        }
    }
}
