using System.ComponentModel.DataAnnotations;

namespace FinanceTrack.Models;

public class TransacaoFormViewModel
{
    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(200, ErrorMessage = "A descrição deve ter até 200 caracteres.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o valor.")]
    [RegularExpression(
        @"^\d{1,10}(,\d{1,2})?$",
        ErrorMessage = "Informe um valor válido. Exemplo: 1500,50.")]
    [Display(Name = "Valor (R$)")]
    public string Valor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data da transação")]
    public DateOnly? DataTransacao { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    [Range(1, int.MaxValue,
        ErrorMessage = "Selecione uma categoria.")]
    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }
}