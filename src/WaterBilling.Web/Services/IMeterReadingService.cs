using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public interface IMeterReadingService
{
    Task<List<MeterReading>> GetByMeterIdAsync(int meterId);
    Task<MeterReading?> GetLatestAsync(int meterId);
    Task CreateAsync(MeterReading reading);
    Task DeleteAsync(int id);
}
