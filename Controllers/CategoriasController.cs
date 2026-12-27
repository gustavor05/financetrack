using FinanceTrack.Data;
using FinanceTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTrack.Controllers;

public class CategoriasController : Controller
{
    private readonly FinanceTrackContext _context;

    public CategoriasController(FinanceTrackContext context)
    {
        _context = context;
    }

    // Listar categorias
    public async Task<IActionResult> Index()
    {
        var categorias = await _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Tipo)
            .ThenBy(c => c.Nome)
            .ToListAsync();

        return View(categorias);
    }

    // Exibir formulário de cadastro
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoriaFormViewModel());
    }

    // Salvar nova categoria
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CategoriaFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nome = model.Nome.Trim();

        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Nome == nome &&
                           c.Tipo == model.Tipo);

        if (categoriaExiste)
        {
            ModelState.AddModelError(
                "Nome",
                "Essa categoria já está cadastrada.");

            return View(model);
        }

        var categoria = new Categoria
        {
            Nome = nome,
            Tipo = model.Tipo
        };

        _context.Categorias.Add(categoria);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] =
            "Categoria cadastrada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // Exibir formulário de edição
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _context.Categorias
            .FindAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        var model = new CategoriaFormViewModel
        {
            Nome = categoria.Nome,
            Tipo = categoria.Tipo
        };

        ViewBag.CategoriaId = id;

        return View(model);
    }

    // Salvar alterações
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CategoriaFormViewModel model)
    {
        ViewBag.CategoriaId = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var categoria = await _context.Categorias
            .FindAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        var nome = model.Nome.Trim();

        var categoriaExiste = await _context.Categorias
            .AnyAsync(c => c.Nome == nome &&
                           c.Tipo == model.Tipo &&
                           c.CategoriaId != id);

        if (categoriaExiste)
        {
            ModelState.AddModelError(
                "Nome",
                "Essa categoria já está cadastrada.");

            return View(model);
        }

        var possuiTransacoes = await _context.Transacoes
            .AnyAsync(t => t.CategoriaId == id);

        if (possuiTransacoes && categoria.Tipo != model.Tipo)
        {
            ModelState.AddModelError(
                "Tipo",
                "Não é possível alterar o tipo de uma categoria vinculada a transações.");

            return View(model);
        }

        categoria.Nome = nome;
        categoria.Tipo = model.Tipo;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] =
            "Categoria atualizada com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // Exibir tela de confirmação de exclusão
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoriaId == id);

        if (categoria == null)
        {
            return NotFound();
        }

        var possuiTransacoes = await _context.Transacoes
            .AnyAsync(t => t.CategoriaId == id);

        if (possuiTransacoes)
        {
            TempData["Erro"] =
                "Não é possível excluir uma categoria vinculada a transações.";

            return RedirectToAction(nameof(Index));
        }

        return View(categoria);
    }

    // Confirmar exclusão
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var categoria = await _context.Categorias
            .FindAsync(id);

        if (categoria == null)
        {
            return NotFound();
        }

        var possuiTransacoes = await _context.Transacoes
            .AnyAsync(t => t.CategoriaId == id);

        if (possuiTransacoes)
        {
            TempData["Erro"] =
                "Não é possível excluir uma categoria vinculada a transações.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Categorias.Remove(categoria);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Categoria excluída com sucesso!";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir a categoria.";
        }

        return RedirectToAction(nameof(Index));
    }
}