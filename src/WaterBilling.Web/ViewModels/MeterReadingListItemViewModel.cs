namespace WaterBilling.Web.ViewModels;

public class MeterReadingListItemViewModel
{
    public int Id { get; set; }
    public DateOnly ReadingDate { get; set; }
    public decimal ReadingM3 { get; set; }
}
