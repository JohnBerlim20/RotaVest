using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RotaVest.Models;
using RotaVest.Filters;
using Microsoft.AspNetCore.Http;
using RotaVest.Repository;
using RotaVest.ViewModels;

namespace RotaVest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDashboardRepository _dashboardRepository;

        public HomeController(
            ILogger<HomeController> logger,
            IDashboardRepository dashboardRepository)
        {
            _logger = logger;
            _dashboardRepository = dashboardRepository;
        }

        [UsuarioLogado]
        public IActionResult Index()
        {
            int usuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value;

            var dashboard = _dashboardRepository.ObterIndicadores(usuarioId);

            dashboard.NomeUsuario = HttpContext.Session.GetString("UsuarioNome") ?? "Estudante";

            return View(dashboard);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
