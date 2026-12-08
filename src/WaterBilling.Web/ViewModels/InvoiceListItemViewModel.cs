using WaterBilling.Web.Models;

namespace WaterBilling.Web.ViewModels;

public class InvoiceListItemViewModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string MeterSerialNumber { get; set; } = string.Empty;
    public DateOnly PeriodFrom { get; set; }
    public DateOnly PeriodTo { get; set; }
    public DateOnly IssueDate { get; set; }
    public InvoiceStatus Status { get; set; }
    public decimal Gross { get; set; }
}
