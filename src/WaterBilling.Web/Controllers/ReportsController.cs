using Microsoft.AspNetCore.Mvc;
using WaterBilling.Web.Services;

namespace WaterBilling.Web.Controllers;

public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        var rows = await _reportService.GetMonthlyConsumptionAndGrossAsync();
        return View(rows);
    }
}
