using System.ComponentModel.DataAnnotations;

namespace FinanceTrack.Models;

public class CategoriaFormViewModel
{
    [Required(ErrorMessage = "Informe o nome da categoria.")]
    [StringLength(100, ErrorMessage = "O nome deve ter até 100 caracteres.")]
    [Display(Name = "Nome da categoria")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo da categoria.")]
    [RegularExpression("^(Receita|Despesa)$",
        ErrorMessage = "Selecione um tipo válido.")]
    public string Tipo { get; set; } = string.Empty;
}