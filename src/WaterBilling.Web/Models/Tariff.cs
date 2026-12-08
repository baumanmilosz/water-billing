namespace WaterBilling.Web.Models;

public class Tariff
{
    public int Id { get; set; }
    public DateOnly ValidFrom { get; set; }
    public decimal WaterPricePerM3 { get; set; }
    public decimal SewagePricePerM3 { get; set; }
    public decimal MonthlyFee { get; set; }
    public decimal VatRate { get; set; }
}
