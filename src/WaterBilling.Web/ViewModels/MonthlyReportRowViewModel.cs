using System.Globalization;

namespace WaterBilling.Web.ViewModels;

public class MonthlyReportRowViewModel
{
    private static readonly CultureInfo PolishCulture = CultureInfo.GetCultureInfo("pl-PL");

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal ConsumptionM3 { get; set; }
    public decimal GrossTotal { get; set; }

    // Właściwość wyliczana, nie kolumna z zapytania — Dapper ją po prostu zignoruje przy
    // mapowaniu. Formatowanie nazwy miesiąca po polsku wymaga jawnie podanej kultury pl-PL,
    // bo cała reszta aplikacji celowo działa na CultureInfo.InvariantCulture (patrz Program.cs).
    public string MonthLabel => new DateOnly(Year, Month, 1).ToString("MMMM yyyy", PolishCulture);
}
