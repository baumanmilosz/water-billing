using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Services;

public interface IReportService
{
    Task<List<MonthlyReportRowViewModel>> GetMonthlyConsumptionAndGrossAsync();
}
