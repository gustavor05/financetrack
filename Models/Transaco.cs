using System;
using System.Collections.Generic;

namespace FinanceTrack.Models;

public partial class Transaco
{
    public int TransacaoId { get; set; }

    public string Descricao { get; set; } = null!;

    public decimal Valor { get; set; }

    public DateOnly DataTransacao { get; set; }

    public int CategoriaId { get; set; }

    public virtual Categoria Categoria { get; set; } = null!;
}
