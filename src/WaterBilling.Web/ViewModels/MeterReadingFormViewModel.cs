using System.ComponentModel.DataAnnotations;

namespace WaterBilling.Web.ViewModels;

public class MeterReadingFormViewModel
{
    public int MeterId { get; set; }
    public string MeterSerialNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data odczytu jest wymagana.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data odczytu")]
    public DateOnly ReadingDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Stan licznika jest wymagany.")]
    [Range(0, 999999, ErrorMessage = "Stan licznika musi być liczbą nieujemną.")]
    [Display(Name = "Stan licznika (m³)")]
    public decimal ReadingM3 { get; set; }
}
