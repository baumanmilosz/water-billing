using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WaterBilling.Web.ViewModels;

public class InvoiceIssueFormViewModel
{
    [Required(ErrorMessage = "Wodomierz jest wymagany.")]
    [Display(Name = "Wodomierz")]
    public int MeterId { get; set; }

    [Required(ErrorMessage = "Początek okresu jest wymagany.")]
    [DataType(DataType.Date)]
    [Display(Name = "Okres od")]
    public DateOnly PeriodFrom { get; set; }

    [Required(ErrorMessage = "Koniec okresu jest wymagany.")]
    [DataType(DataType.Date)]
    [Display(Name = "Okres do")]
    public DateOnly PeriodTo { get; set; }

    public List<SelectListItem> Meters { get; set; } = new();
}
