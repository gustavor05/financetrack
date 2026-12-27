namespace FinanceTrack.Models;

public class DashboardViewModel
{
    // Filtro anual
    public int Ano { get; set; }

    public List<int> AnosDisponiveis { get; set; } = new();

    // Indicadores financeiros
    public decimal TotalReceitas { get; set; }

    public decimal TotalDespesas { get; set; }

    public decimal Saldo =>
        TotalReceitas - TotalDespesas;

    public decimal TaxaEconomia =>
        TotalReceitas > 0
            ? (Saldo / TotalReceitas) * 100
            : 0;

    public int TotalTransacoes { get; set; }

    // Evolução financeira mensal
    public List<EvolucaoMensalViewModel> EvolucaoMensal
        { get; set; } = new();

    // Distribuição por categoria
    public List<CategoriaResumoViewModel> DespesasPorCategoria
        { get; set; } = new();

    public List<CategoriaResumoViewModel> ReceitasPorCategoria
        { get; set; } = new();

    // Últimas movimentações
    public List<Transaco> UltimasTransacoes
        { get; set; } = new();
}

public class EvolucaoMensalViewModel
{
    public int Mes { get; set; }

    public string NomeMes { get; set; } = string.Empty;

    public decimal Receitas { get; set; }

    public decimal Despesas { get; set; }

    public decimal Saldo => Receitas - Despesas;
}

public class CategoriaResumoViewModel
{
    public string Categoria { get; set; } = string.Empty;

    public decimal Total { get; set; }

    public decimal Percentual { get; set; }
}