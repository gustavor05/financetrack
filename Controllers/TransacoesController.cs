using System.Globalization;
using FinanceTrack.Data;
using FinanceTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceTrack.Controllers;

public class TransacoesController : Controller
{
    private readonly FinanceTrackContext _context;

    public TransacoesController(FinanceTrackContext context)
    {
        _context = context;
    }

    // Listar e filtrar transações financeiras
    [HttpGet]
    public async Task<IActionResult> Index(
        int? mes,
        int? ano,
        string? tipo,
        int? categoriaId)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        var consulta = _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Categoria)
            .AsQueryable();

        // Filtro por mês
        if (mes.HasValue &&
            mes.Value >= 1 &&
            mes.Value <= 12)
        {
            consulta = consulta.Where(
                t => t.DataTransacao.Month == mes.Value);
        }
        else
        {
            mes = null;
        }

        // Filtro por ano
        if (ano.HasValue &&
            ano.Value >= 1 &&
            ano.Value <= 9999)
        {
            consulta = consulta.Where(
                t => t.DataTransacao.Year == ano.Value);
        }
        else
        {
            ano = null;
        }

        // Filtro por tipo
        if (tipo == "Receita" || tipo == "Despesa")
        {
            consulta = consulta.Where(
                t => t.Categoria.Tipo == tipo);
        }
        else
        {
            tipo = null;
        }

        // Filtro por categoria
        if (categoriaId.HasValue && categoriaId.Value > 0)
        {
            consulta = consulta.Where(
                t => t.CategoriaId == categoriaId.Value);
        }
        else
        {
            categoriaId = null;
        }

        // Executar consulta filtrada
        var transacoes = await consulta
            .OrderByDescending(t => t.DataTransacao)
            .ThenByDescending(t => t.TransacaoId)
            .ToListAsync();

        // Buscar anos disponíveis no banco
        var anosDisponiveis = await _context.Transacoes
            .AsNoTracking()
            .Select(t => t.DataTransacao.Year)
            .Distinct()
            .OrderByDescending(a => a)
            .ToListAsync();

        if (!anosDisponiveis.Contains(DateTime.Today.Year))
        {
            anosDisponiveis.Add(DateTime.Today.Year);
        }

        if (ano.HasValue &&
            !anosDisponiveis.Contains(ano.Value))
        {
            anosDisponiveis.Add(ano.Value);
        }

        // Buscar categorias disponíveis
        var categorias = await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Tipo)
            .ThenBy(c => c.Nome)
            .ToListAsync();

        // Montar ViewModel
        var model = new TransacaoFiltroViewModel
        {
            Mes = mes,
            Ano = ano,
            Tipo = tipo,
            CategoriaId = categoriaId,

            Transacoes = transacoes,

            Meses = Enumerable.Range(1, 12)
                .Select(m => new SelectListItem
                {
                    Value = m.ToString(),

                    Text = cultura.TextInfo.ToTitleCase(
                        cultura.DateTimeFormat.GetMonthName(m))
                })
                .ToList(),

            Anos = anosDisponiveis
                .OrderByDescending(a => a)
                .Select(a => new SelectListItem
                {
                    Value = a.ToString(),
                    Text = a.ToString()
                })
                .ToList(),

            Categorias = categorias
                .Select(c => new SelectListItem
                {
                    Value = c.CategoriaId.ToString(),
                    Text = c.Nome + " - " + c.Tipo
                })
                .ToList()
        };

        return View(model);
    }

    // Carregar categorias para o formulário
    private async Task CarregarCategoriasAsync(
        int? categoriaSelecionada = null)
    {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Tipo)
            .ThenBy(c => c.Nome)
            .Select(c => new
            {
                Id = c.CategoriaId,
                Nome = c.Nome + " - " + c.Tipo
            })
            .ToListAsync();

        ViewBag.Categorias = new SelectList(
            categorias,
            "Id",
            "Nome",
            categoriaSelecionada
        );
    }

    // Validar informações da transação
    private async Task<decimal> ValidarTransacaoAsync(
        TransacaoFormViewModel model)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        var valorValido = decimal.TryParse(
            model.Valor,
            NumberStyles.AllowDecimalPoint,
            cultura,
            out decimal valor
        );

        if (!valorValido ||
            valor <= 0 ||
            valor > 9999999999.99m)
        {
            ModelState.AddModelError(
                "Valor",
                "Informe um valor válido maior que zero."
            );
        }

        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.CategoriaId == model.CategoriaId);

        if (!categoriaExiste)
        {
            ModelState.AddModelError(
                "CategoriaId",
                "Selecione uma categoria válida."
            );
        }

        return valor;
    }

    // Exibir formulário de cadastro
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CarregarCategoriasAsync();

        return View(new TransacaoFormViewModel());
    }

    // Salvar nova transação
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        TransacaoFormViewModel model)
    {
        var valor = await ValidarTransacaoAsync(model);

        if (!ModelState.IsValid)
        {
            await CarregarCategoriasAsync(model.CategoriaId);

            return View(model);
        }

        var transacao = new Transaco
        {
            Descricao = model.Descricao.Trim(),
            Valor = valor,
            DataTransacao = model.DataTransacao!.Value,
            CategoriaId = model.CategoriaId
        };

        try
        {
            _context.Transacoes.Add(transacao);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Transação cadastrada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível salvar a transação."
            );

            await CarregarCategoriasAsync(model.CategoriaId);

            return View(model);
        }
    }

    // Exibir formulário de edição
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var transacao = await _context.Transacoes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TransacaoId == id);

        if (transacao == null)
        {
            return NotFound();
        }

        var cultura = CultureInfo.GetCultureInfo("pt-BR");

        var model = new TransacaoFormViewModel
        {
            Descricao = transacao.Descricao,
            Valor = transacao.Valor.ToString("F2", cultura),
            DataTransacao = transacao.DataTransacao,
            CategoriaId = transacao.CategoriaId
        };

        ViewBag.TransacaoId = id;

        await CarregarCategoriasAsync(model.CategoriaId);

        return View(model);
    }

    // Salvar alterações
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        TransacaoFormViewModel model)
    {
        ViewBag.TransacaoId = id;

        var transacao = await _context.Transacoes
            .FindAsync(id);

        if (transacao == null)
        {
            return NotFound();
        }

        var valor = await ValidarTransacaoAsync(model);

        if (!ModelState.IsValid)
        {
            await CarregarCategoriasAsync(model.CategoriaId);

            return View(model);
        }

        transacao.Descricao = model.Descricao.Trim();
        transacao.Valor = valor;
        transacao.DataTransacao = model.DataTransacao!.Value;
        transacao.CategoriaId = model.CategoriaId;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Transação atualizada com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível atualizar a transação."
            );

            await CarregarCategoriasAsync(model.CategoriaId);

            return View(model);
        }
    }

    // Exibir confirmação de exclusão
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var transacao = await _context.Transacoes
            .AsNoTracking()
            .Include(t => t.Categoria)
            .FirstOrDefaultAsync(t => t.TransacaoId == id);

        if (transacao == null)
        {
            return NotFound();
        }

        return View(transacao);
    }

    // Confirmar exclusão
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transacao = await _context.Transacoes
            .FindAsync(id);

        if (transacao == null)
        {
            return NotFound();
        }

        try
        {
            _context.Transacoes.Remove(transacao);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Transação excluída com sucesso!";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir a transação.";
        }

        return RedirectToAction(nameof(Index));
    }
}