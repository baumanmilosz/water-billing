using WaterBilling.Web.Models;

namespace WaterBilling.Web.ViewModels;

public static class InvoiceStatusDisplay
{
    public static string ToPolishLabel(this InvoiceStatus status) => status switch
    {
        InvoiceStatus.Issued => "Wystawiona",
        InvoiceStatus.Cancelled => "Anulowana",
        _ => status.ToString()
    };
}
