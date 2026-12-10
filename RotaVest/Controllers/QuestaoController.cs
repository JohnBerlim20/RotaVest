using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RotaVest.Filters;
using RotaVest.Models;
using RotaVest.Repository;
using RotaVest.ViewModels;

namespace RotaVest.Controllers
{
    public class QuestaoController : Controller
    {
        private readonly IQuestaoRepository _questaoRepository;
        private readonly ITentativaRepository _tentativaRepository;

        public QuestaoController(
            IQuestaoRepository questaoRepository,
            ITentativaRepository tentativaRepository)
        {
            _questaoRepository = questaoRepository;
            _tentativaRepository = tentativaRepository;
        }

        [UsuarioLogado]
        public IActionResult Index(int conteudoId, int disciplinaId)
        {
            if (conteudoId <= 0 || disciplinaId <= 0)
            {
                return BadRequest();
            }

            var questoes = _questaoRepository.ObterPorConteudo(conteudoId);

            var model = questoes.Select(q => new QuestaoViewModel
            {
                Id = q.Id,
                Enunciado = q.Enunciado,
                Dificuldade = q.Dificuldade,
                Ano = q.Ano,
                Vestibular = q.Vestibular,

                Alternativas = q.Alternativas
                    .OrderBy(a => a.Ordem)
                    .Select(a => new AlternativaViewModel
                    {
                        Id = a.Id,
                        Texto = a.Texto,
                        Ordem = a.Ordem
                    })
                    .ToList()
            }).ToList();

            ViewBag.ConteudoId = conteudoId;
            ViewBag.DisciplinaId = disciplinaId;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [UsuarioLogado]
        public IActionResult Responder(ResponderQuestaoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            var questao = _questaoRepository.BuscarPorId(model.QuestaoId);

            if (questao == null)
            {
                return NotFound("Questão não encontrada.");
            }

            var alternativaSelecionada = questao.Alternativas
                .FirstOrDefault(a => a.Id == model.AlternativaId);

            if (alternativaSelecionada == null)
            {
                return BadRequest("A alternativa selecionada não pertence à questão.");
            }

            if (questao.Alternativas.Count(a => a.Correta) != 1)
            {
                return BadRequest("A questão precisa possuir exatamente uma alternativa correta.");
            }

            var alternativaCorreta = questao.Alternativas
                .First(a => a.Correta);

            bool acertou = alternativaSelecionada.Correta;

            var tentativa = new Tentativa
            {
                UsuarioId = usuarioId.Value,
                QuestaoId = questao.Id,
                AlternativaId = alternativaSelecionada.Id,
                Acertou = acertou,
                DataResposta = DateTime.Now
            };

            _tentativaRepository.Adicionar(tentativa);

            var resultado = new ResultadoQuestaoViewModel
            {
                QuestaoId = questao.Id,
                Enunciado = questao.Enunciado,
                Acertou = acertou,
                AlternativaSelecionada = alternativaSelecionada.Texto,
                AlternativaCorreta = alternativaCorreta.Texto,
                Explicacao = questao.Explicacao
            };

            return View("Resultado", resultado);
        }
    }
}
