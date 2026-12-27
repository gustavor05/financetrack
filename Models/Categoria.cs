using System;
using System.Collections.Generic;

namespace FinanceTrack.Models;

public partial class Categoria
{
    public int CategoriaId { get; set; }

    public string Nome { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<Transaco> Transacos { get; set; } = new List<Transaco>();
}
