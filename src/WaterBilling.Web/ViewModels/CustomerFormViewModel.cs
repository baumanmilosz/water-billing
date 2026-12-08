using System.ComponentModel.DataAnnotations;

namespace WaterBilling.Web.ViewModels;

public class CustomerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa jest wymagana.")]
    [StringLength(200, ErrorMessage = "Nazwa może mieć maksymalnie 200 znaków.")]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "NIP jest wymagany.")]
    [StringLength(20, ErrorMessage = "NIP może mieć maksymalnie 20 znaków.")]
    [Display(Name = "NIP")]
    public string TaxId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres jest wymagany.")]
    [StringLength(300, ErrorMessage = "Adres może mieć maksymalnie 300 znaków.")]
    [Display(Name = "Adres")]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Aktywny")]
    public bool IsActive { get; set; } = true;
}
