using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public interface IMeterService
{
    Task<List<Meter>> GetAllWithCustomerAsync();
    Task<Meter?> GetByIdAsync(int id);
    Task<Meter?> GetWithDetailsAsync(int id);
    Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null);
    Task CreateAsync(Meter meter);
    Task UpdateAsync(Meter meter);
    Task DeleteAsync(int id);
}
