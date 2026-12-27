using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinanceTrack.Models;

public class TransacaoFiltroViewModel
{
    public int? Mes { get; set; }

    public int? Ano { get; set; }

    public string? Tipo { get; set; }

    public int? CategoriaId { get; set; }

    public List<Transaco> Transacoes { get; set; } = new();

    public List<SelectListItem> Meses { get; set; } = new();

    public List<SelectListItem> Anos { get; set; } = new();

    public List<SelectListItem> Categorias { get; set; } = new();

    public decimal TotalReceitas => Transacoes
        .Where(t => t.Categoria.Tipo == "Receita")
        .Sum(t => t.Valor);

    public decimal TotalDespesas => Transacoes
        .Where(t => t.Categoria.Tipo == "Despesa")
        .Sum(t => t.Valor);

    public decimal Saldo => TotalReceitas - TotalDespesas;

    public int TotalTransacoes => Transacoes.Count;
}