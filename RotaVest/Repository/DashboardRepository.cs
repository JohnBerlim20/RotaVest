using Microsoft.EntityFrameworkCore;
using RotaVest.Data;
using RotaVest.ViewModels;

namespace RotaVest.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DatabaseContext _context;

        public DashboardRepository(DatabaseContext context)
        {
            _context = context;
        }

        public DashboardViewModel ObterIndicadores(int usuarioId)
        {
            var tentativas = _context.Tentativas
                .Where(t => t.UsuarioId == usuarioId);

            int totalTentativas = tentativas.Count();

            int acertos = tentativas.Count(t => t.Acertou);

            int erros = totalTentativas - acertos;

            double taxaAcerto = totalTentativas > 0
                ? (double)acertos / totalTentativas * 100
                : 0;

            var desempenho = tentativas
                .GroupBy(t => new
                {
                    t.Questao!.Conteudo!.Disciplina!.Id,
                    t.Questao.Conteudo.Disciplina.Nome
                })
                .Select(g => new
                {
                    NomeDisciplina = g.Key.Nome,
                    TotalTentativas = g.Count(),
                    Acertos = g.Count(t => t.Acertou)
                })
                .ToList();

            var desempenhoPorDisciplina = desempenho
                .Select(d => new DesempenhoDisciplinaViewModel
                {
                    NomeDisciplina = d.NomeDisciplina,
                    TotalTentativas = d.TotalTentativas,
                    Acertos = d.Acertos,
                    Erros = d.TotalTentativas - d.Acertos,
                    TaxaAcerto = d.TotalTentativas > 0
                        ? (double)d.Acertos / d.TotalTentativas * 100
                        : 0
                })
                .OrderBy(d => d.NomeDisciplina)
                .ToList();

            DateTime dataInicio = DateTime.Today.AddDays(-6);

            var tentativasSemana = _context.Tentativas
                .AsNoTracking()
                .Where(t =>
                    t.UsuarioId == usuarioId &&
                    t.DataResposta >= dataInicio &&
                    t.DataResposta < dataInicio.AddDays(7))
                .Select(t => new
                {
                    t.DataResposta,
                    t.Acertou
                })
                .ToList();

            var tentativasPorDia = tentativasSemana
                .GroupBy(t => t.DataResposta.Date)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Total = g.Count(),
                        Acertos = g.Count(t => t.Acertou)
                    }
                );

            var evolucaoSemanal = Enumerable.Range(0, 7)
                .Select(dia =>
                {
                    DateTime data = dataInicio.AddDays(dia);

                    int totalDia = 0;
                    int acertosDia = 0;

                    if (tentativasPorDia.TryGetValue(data, out var dados))
                    {
                        totalDia = dados.Total;
                        acertosDia = dados.Acertos;
                    }

                    return new EvolucaoDiariaViewModel
                    {
                        Data = data,
                        TotalTentativas = totalDia,
                        Acertos = acertosDia,
                        Erros = totalDia - acertosDia,
                        TaxaAcerto = totalDia > 0
                            ? (double)acertosDia / totalDia * 100
                            : 0
                    };
                })
                .ToList();

            return new DashboardViewModel
            {
                TotalTentativas = totalTentativas,
                Acertos = acertos,
                Erros = erros,
                TaxaAcerto = taxaAcerto,
                DesempenhoPorDisciplina = desempenhoPorDisciplina,
                EvolucaoSemanal = evolucaoSemanal
            };
        }
    }
}
