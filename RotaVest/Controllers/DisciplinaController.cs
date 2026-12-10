using Microsoft.AspNetCore.Mvc;
using RotaVest.Filters;
using RotaVest.Repository;

namespace RotaVest.Controllers
{
    public class DisciplinaController : Controller
    {
        private readonly IDisciplinaRepository _disciplinaRepository;

        public DisciplinaController(IDisciplinaRepository disciplinaRepository)
        {
            _disciplinaRepository = disciplinaRepository;
        }

        [UsuarioLogado]
        public IActionResult Index()
        {
            var areas = _disciplinaRepository.ObterAreasComDisciplinas();

            return View(areas);
        }
    }
}
