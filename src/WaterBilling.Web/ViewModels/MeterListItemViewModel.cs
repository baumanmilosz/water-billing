namespace WaterBilling.Web.ViewModels;

public class MeterListItemViewModel
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string ServiceAddress { get; set; } = string.Empty;
    public DateOnly InstalledOn { get; set; }
    public string CustomerName { get; set; } = string.Empty;
}
