namespace WaterBilling.Web.ViewModels;

public class MeterReadingListItemViewModel
{
    public DateOnly ReadingDate { get; set; }
    public decimal ReadingM3 { get; set; }
}
