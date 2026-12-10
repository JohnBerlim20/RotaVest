using RotaVest.Data;
using RotaVest.Models;

namespace RotaVest.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DatabaseContext _context;

        public UsuarioRepository(DatabaseContext context)
        {
            _context = context;
        }

        public void Adicionar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public Usuario? BuscarPorEmail(string email)
        {
            return _context.Usuarios
                .FirstOrDefault(u => u.Email == email);
        }

        public Usuario? BuscarPorId(int usuarioId)
        {
            return _context.Usuarios
                .FirstOrDefault(u => u.Id == usuarioId);
        }

        public void Atualizar(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }

        public void Excluir(Usuario usuario)
        {
            var tentativas = _context.Tentativas
                .Where(t => t.UsuarioId == usuario.Id)
                .ToList();

            _context.Tentativas.RemoveRange(tentativas);

            _context.Usuarios.Remove(usuario);

            _context.SaveChanges();
        }
    }
}
