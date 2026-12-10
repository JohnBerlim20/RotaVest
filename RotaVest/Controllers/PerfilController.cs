using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RotaVest.Filters;
using RotaVest.Models;
using RotaVest.Repository;
using RotaVest.Services;
using RotaVest.ViewModels;

namespace RotaVest.Controllers
{
    [UsuarioLogado]
    public class PerfilController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordService _passwordService;

        public PerfilController(
            IUsuarioRepository usuarioRepository,
            PasswordService passwordService)
        {
            _usuarioRepository = usuarioRepository;
            _passwordService = passwordService;
        }

        private Usuario? ObterUsuarioAtual()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (!usuarioId.HasValue)
            {
                return null;
            }

            return _usuarioRepository.BuscarPorId(usuarioId.Value);
        }

        private PerfilViewModel CriarPerfilViewModel(Usuario usuario)
        {
            return new PerfilViewModel
            {
                Nome = usuario.Nome,
                Email = usuario.Email,

                Edicao = new EditarPerfilViewModel
                {
                    Nome = usuario.Nome,
                    Email = usuario.Email
                }
            };
        }

        [HttpGet]
        public IActionResult Index()
        {
            var usuario = ObterUsuarioAtual();

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            return View(CriarPerfilViewModel(usuario));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(
            [Bind(Prefix = "Edicao")] EditarPerfilViewModel model)
        {
            var usuario = ObterUsuarioAtual();

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                var perfil = CriarPerfilViewModel(usuario);
                perfil.Edicao = model;
                return View("Index", perfil);
            }

            string email = model.Email.Trim();

            var usuarioExistente = _usuarioRepository.BuscarPorEmail(email);

            if (usuarioExistente != null && usuarioExistente.Id != usuario.Id)
            {
                ModelState.AddModelError(
                    "Edicao.Email",
                    "Este e-mail já está sendo utilizado por outra conta."
                );

                var perfil = CriarPerfilViewModel(usuario);
                perfil.Edicao = model;

                return View("Index", perfil);
            }

            usuario.Nome = model.Nome.Trim();
            usuario.Email = email;

            _usuarioRepository.Atualizar(usuario);

            HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email);

            TempData["MensagemSucesso"] = "Seus dados foram atualizados com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AlterarSenha(
            [Bind(Prefix = "AlteracaoSenha")] AlterarSenhaViewModel model)
        {
            var usuario = ObterUsuarioAtual();

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                var perfil = CriarPerfilViewModel(usuario);
                perfil.AlteracaoSenha = model;
                return View("Index", perfil);
            }

            if (!_passwordService.VerificarSenha(model.SenhaAtual, usuario.SenhaHash))
            {
                ModelState.AddModelError(
                    "AlteracaoSenha.SenhaAtual",
                    "A senha atual informada está incorreta."
                );

                var perfil = CriarPerfilViewModel(usuario);
                perfil.AlteracaoSenha = model;

                return View("Index", perfil);
            }

            if (model.SenhaAtual == model.NovaSenha)
            {
                ModelState.AddModelError(
                    "AlteracaoSenha.NovaSenha",
                    "A nova senha deve ser diferente da senha atual."
                );

                var perfil = CriarPerfilViewModel(usuario);
                perfil.AlteracaoSenha = model;

                return View("Index", perfil);
            }

            usuario.SenhaHash = _passwordService.GerarHash(model.NovaSenha);

            _usuarioRepository.Atualizar(usuario);

            TempData["MensagemSucesso"] = "Sua senha foi alterada com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExcluirConta(
            [Bind(Prefix = "ExclusaoConta")] ExcluirContaViewModel model)
        {
            var usuario = ObterUsuarioAtual();

            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                var perfil = CriarPerfilViewModel(usuario);
                perfil.ExclusaoConta = model;
                return View("Index", perfil);
            }

            if (!_passwordService.VerificarSenha(model.SenhaAtual, usuario.SenhaHash))
            {
                ModelState.AddModelError(
                    "ExclusaoConta.SenhaAtual",
                    "A senha informada está incorreta."
                );

                var perfil = CriarPerfilViewModel(usuario);
                perfil.ExclusaoConta = model;

                return View("Index", perfil);
            }

            _usuarioRepository.Excluir(usuario);

            HttpContext.Session.Clear();

            TempData["MensagemSucesso"] = "Sua conta foi excluída com sucesso.";

            return RedirectToAction("Index", "Login");
        }
    }
}
