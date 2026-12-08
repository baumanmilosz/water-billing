namespace WaterBilling.Web.ViewModels;

public class InvoiceLineItemViewModel
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitNetPrice { get; set; }
    public decimal VatRate { get; set; }
    public decimal Net { get; set; }
    public decimal Vat { get; set; }
    public decimal Gross { get; set; }
}
