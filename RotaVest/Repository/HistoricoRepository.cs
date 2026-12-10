using Microsoft.EntityFrameworkCore;
using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class HistoricoRepository : IHistoricoRepository
    {
        private readonly DatabaseContext _context;

        public HistoricoRepository(DatabaseContext context)
        {
            _context = context;
        }

        public List<Tentativa> ObterPorUsuario(int usuarioId)
        {
            return _context.Tentativas
                .AsNoTracking()
                .Where(t => t.UsuarioId == usuarioId)
                .Include(t => t.Questao!)
                    .ThenInclude(q => q.Conteudo!)
                        .ThenInclude(c => c.Disciplina)
                .Include(t => t.Alternativa)
                .OrderByDescending(t => t.DataResposta)
                .ToList();
        }
    }
}
