using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WaterBilling.Web.ViewModels;

public class MeterFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klient jest wymagany.")]
    [Display(Name = "Klient")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Numer seryjny jest wymagany.")]
    [StringLength(50, ErrorMessage = "Numer seryjny może mieć maksymalnie 50 znaków.")]
    [Display(Name = "Numer seryjny")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres instalacji jest wymagany.")]
    [StringLength(300, ErrorMessage = "Adres może mieć maksymalnie 300 znaków.")]
    [Display(Name = "Adres instalacji")]
    public string ServiceAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data instalacji jest wymagana.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data instalacji")]
    public DateOnly InstalledOn { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public List<SelectListItem> Customers { get; set; } = new();
}
