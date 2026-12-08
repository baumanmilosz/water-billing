namespace WaterBilling.Web.ViewModels;

public class MeterDetailsViewModel
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string ServiceAddress { get; set; } = string.Empty;
    public DateOnly InstalledOn { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public List<MeterReadingListItemViewModel> Readings { get; set; } = new();
}
