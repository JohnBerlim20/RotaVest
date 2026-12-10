using Microsoft.AspNetCore.Mvc;
using RotaVest.Filters;
using RotaVest.Repository;

namespace RotaVest.Controllers
{
    public class ConteudoController : Controller
    {
        private readonly IConteudoRepository _conteudoRepository;

        public ConteudoController(IConteudoRepository conteudoRepository)
        {
            _conteudoRepository = conteudoRepository;
        }

        [UsuarioLogado]
        public IActionResult Index(int disciplinaId)
        {
            if (disciplinaId <= 0)
            {
                return BadRequest();
            }

            var conteudos = _conteudoRepository.ObterPorDisciplina(disciplinaId);

            ViewBag.DisciplinaId = disciplinaId;

            return View(conteudos);
        }
    }
}
