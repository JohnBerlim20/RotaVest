using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RotaVest.Filters;
using RotaVest.Repository;

namespace RotaVest.Controllers
{
    public class HistoricoController : Controller
    {
        private readonly IHistoricoRepository _historicoRepository;

        public HistoricoController(IHistoricoRepository historicoRepository)
        {
            _historicoRepository = historicoRepository;
        }

        [UsuarioLogado]
        public IActionResult Index()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            var tentativas = _historicoRepository.ObterPorUsuario(usuarioId.Value);

            return View(tentativas);
        }
    }
}
