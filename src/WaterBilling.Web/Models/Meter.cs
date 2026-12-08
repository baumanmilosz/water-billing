namespace WaterBilling.Web.Models;

public class Meter
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string ServiceAddress { get; set; } = string.Empty;
    public DateOnly InstalledOn { get; set; }

    public List<MeterReading> Readings { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();
}
