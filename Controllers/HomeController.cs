using System.Diagnostics;
using System.Globalization;
using FinanceTrack.Data;
using FinanceTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTrack.Controllers;

public class HomeController : Controller
{
    private readonly FinanceTrackContext _context;

    public HomeController(FinanceTrackContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? ano)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        var anoSelecionado = ano ?? DateTime.Today.Year;

        if (anoSelecionado < 1 || anoSelecionado > 9999)
        {
            anoSelecionado = DateTime.Today.Year;
        }

        // Consulta principal do período
        var consulta = _context.Transacoes
            .AsNoTracking()
            .Where(t => t.DataTransacao.Year == anoSelecionado);

        // Indicadores financeiros
        var indicadores = await consulta
            .GroupBy(t => 1)
            .Select(g => new
            {
                TotalReceitas = g.Sum(t =>
                    t.Categoria.Tipo == "Receita"
                        ? t.Valor : 0m),

                TotalDespesas = g.Sum(t =>
                    t.Categoria.Tipo == "Despesa"
                        ? t.Valor : 0m),

                TotalTransacoes = g.Count()
            })
            .FirstOrDefaultAsync();

        var totalReceitas = indicadores?.TotalReceitas ?? 0m;

        var totalDespesas = indicadores?.TotalDespesas ?? 0m;

        // Evolução financeira mensal
        var resumoMensal = await consulta
            .GroupBy(t => t.DataTransacao.Month)
            .Select(g => new
            {
                Mes = g.Key,

                Receitas = g.Sum(t =>
                    t.Categoria.Tipo == "Receita"
                        ? t.Valor : 0m),

                Despesas = g.Sum(t =>
                    t.Categoria.Tipo == "Despesa"
                        ? t.Valor : 0m)
            })
            .ToListAsync();

        var evolucaoMensal = Enumerable.Range(1, 12)
            .Select(mes =>
            {
                var dados = resumoMensal
                    .FirstOrDefault(r => r.Mes == mes);

                return new EvolucaoMensalViewModel
                {
                    Mes = mes,

                    NomeMes = cultura.TextInfo.ToTitleCase(
                        cultura.DateTimeFormat
                            .GetAbbreviatedMonthName(mes)),

                    Receitas = dados?.Receitas ?? 0m,

                    Despesas = dados?.Despesas ?? 0m
                };
            })
            .ToList();

        // Despesas por categoria
        var despesasPorCategoria = await consulta
            .Where(t => t.Categoria.Tipo == "Despesa")
            .GroupBy(t => t.Categoria.Nome)
            .Select(g => new CategoriaResumoViewModel
            {
                Categoria = g.Key,

                Total = g.Sum(t => t.Valor)
            })
            .OrderByDescending(c => c.Total)
            .ToListAsync();

        foreach (var categoria in despesasPorCategoria)
        {
            categoria.Percentual = totalDespesas > 0
                ? (categoria.Total / totalDespesas) * 100
                : 0;
        }

        // Receitas por categoria
        var receitasPorCategoria = await consulta
            .Where(t => t.Categoria.Tipo == "Receita")
            .GroupBy(t => t.Categoria.Nome)
            .Select(g => new CategoriaResumoViewModel
            {
                Categoria = g.Key,

                Total = g.Sum(t => t.Valor)
            })
            .OrderByDescending(c => c.Total)
            .ToListAsync();

        foreach (var categoria in receitasPorCategoria)
        {
            categoria.Percentual = totalReceitas > 0
                ? (categoria.Total / totalReceitas) * 100
                : 0;
        }

        // Últimas cinco movimentações
        var ultimasTransacoes = await consulta
            .Include(t => t.Categoria)
            .OrderByDescending(t => t.DataTransacao)
            .ThenByDescending(t => t.TransacaoId)
            .Take(5)
            .ToListAsync();

        // Anos disponíveis
        var anosDisponiveis = await _context.Transacoes
            .AsNoTracking()
            .Select(t => t.DataTransacao.Year)
            .Distinct()
            .ToListAsync();

        if (!anosDisponiveis.Contains(DateTime.Today.Year))
        {
            anosDisponiveis.Add(DateTime.Today.Year);
        }

        if (!anosDisponiveis.Contains(anoSelecionado))
        {
            anosDisponiveis.Add(anoSelecionado);
        }

        // Construção do ViewModel
        var model = new DashboardViewModel
        {
            Ano = anoSelecionado,

            AnosDisponiveis = anosDisponiveis
                .OrderByDescending(a => a)
                .ToList(),

            TotalReceitas = totalReceitas,

            TotalDespesas = totalDespesas,

            TotalTransacoes =
                indicadores?.TotalTransacoes ?? 0,

            EvolucaoMensal = evolucaoMensal,

            DespesasPorCategoria = despesasPorCategoria,

            ReceitasPorCategoria = receitasPorCategoria,

            UltimasTransacoes = ultimasTransacoes
        };

        // Enviar os dados para a página inicial
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}