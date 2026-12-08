namespace WaterBilling.Web.ViewModels;

public class CustomerDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<MeterListItemViewModel> Meters { get; set; } = new();
}
