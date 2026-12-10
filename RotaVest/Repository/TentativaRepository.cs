using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class TentativaRepository : ITentativaRepository
    {
        private readonly DatabaseContext _context;

        public TentativaRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void Adicionar(Tentativa tentativa)
        {
            _context.Tentativas.Add(tentativa);
            _context.SaveChanges();
        }
    }
}
