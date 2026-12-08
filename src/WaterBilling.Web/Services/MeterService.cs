using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public class MeterService : IMeterService
{
    private readonly ApplicationDbContext _db;

    public MeterService(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<Meter>> GetAllWithCustomerAsync() =>
        _db.Meters.AsNoTracking()
            .Include(m => m.Customer)
            .OrderBy(m => m.SerialNumber)
            .ToListAsync();

    public Task<Meter?> GetByIdAsync(int id) =>
        _db.Meters.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);

    public Task<Meter?> GetWithDetailsAsync(int id) =>
        _db.Meters.AsNoTracking()
            .Include(m => m.Customer)
            .Include(m => m.Readings.OrderByDescending(r => r.ReadingDate))
            .FirstOrDefaultAsync(m => m.Id == id);

    public Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null) =>
        _db.Meters.AsNoTracking()
            .AnyAsync(m => m.SerialNumber == serialNumber && (excludeId == null || m.Id != excludeId.Value));

    public async Task CreateAsync(Meter meter)
    {
        _db.Meters.Add(meter);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Meter meter)
    {
        var existing = await _db.Meters.FirstOrDefaultAsync(m => m.Id == meter.Id)
            ?? throw new DomainException("Nie znaleziono wodomierza.");

        existing.CustomerId = meter.CustomerId;
        existing.SerialNumber = meter.SerialNumber;
        existing.ServiceAddress = meter.ServiceAddress;
        existing.InstalledOn = meter.InstalledOn;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _db.Meters.FirstOrDefaultAsync(m => m.Id == id)
            ?? throw new DomainException("Nie znaleziono wodomierza.");

        _db.Meters.Remove(existing);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new DomainException("Nie można usunąć wodomierza, który ma zarejestrowane odczyty lub faktury.");
        }
    }
}
