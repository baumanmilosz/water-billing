namespace WaterBilling.Web.Models;

public class MeterReading
{
    public int Id { get; set; }
    public int MeterId { get; set; }
    public Meter? Meter { get; set; }
    public DateOnly ReadingDate { get; set; }
    public decimal ReadingM3 { get; set; }
}
