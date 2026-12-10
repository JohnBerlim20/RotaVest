using Microsoft.AspNetCore.Mvc;
using RotaVest.Models;
using RotaVest.Repository;
using RotaVest.Services;
using RotaVest.ViewModels;

namespace RotaVest.Controllers
{
    public class CadastroController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordService _passwordService;

        public CadastroController(
            IUsuarioRepository usuarioRepository,
            PasswordService passwordService)
        {
            _usuarioRepository = usuarioRepository;
            _passwordService = passwordService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CadastroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim();

            var usuarioExistente = _usuarioRepository.BuscarPorEmail(email);

            if (usuarioExistente != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Este e-mail já está cadastrado."
                );

                return View(model);
            }

            var usuario = new Usuario
            {
                Nome = model.Nome.Trim(),
                Email = email,
                SenhaHash = _passwordService.GerarHash(model.Senha)
            };

            _usuarioRepository.Adicionar(usuario);

            TempData["MensagemSucesso"] = "Cadastro realizado com sucesso. Faça seu login.";

            return RedirectToAction("Index", "Login");
        }
    }
}
