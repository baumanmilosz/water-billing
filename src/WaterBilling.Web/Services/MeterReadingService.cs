using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public class MeterReadingService : IMeterReadingService
{
    private readonly ApplicationDbContext _db;

    public MeterReadingService(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<MeterReading>> GetByMeterIdAsync(int meterId) =>
        _db.MeterReadings.AsNoTracking()
            .Where(r => r.MeterId == meterId)
            .OrderByDescending(r => r.ReadingDate)
            .ToListAsync();

    public Task<MeterReading?> GetLatestAsync(int meterId) =>
        _db.MeterReadings.AsNoTracking()
            .Where(r => r.MeterId == meterId)
            .OrderByDescending(r => r.ReadingDate)
            .FirstOrDefaultAsync();

    public async Task CreateAsync(MeterReading reading)
    {
        var latest = await _db.MeterReadings
            .Where(r => r.MeterId == reading.MeterId)
            .OrderByDescending(r => r.ReadingDate)
            .FirstOrDefaultAsync();

        if (latest is not null)
        {
            if (reading.ReadingDate <= latest.ReadingDate)
            {
                throw new DomainException(
                    $"Data odczytu musi być późniejsza niż poprzedni odczyt ({latest.ReadingDate:yyyy-MM-dd}).");
            }

            if (reading.ReadingM3 < latest.ReadingM3)
            {
                throw new DomainException(
                    $"Odczyt nie może być niższy niż poprzedni odczyt ({latest.ReadingM3:0.000} m³).");
            }
        }

        _db.MeterReadings.Add(reading);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var reading = await _db.MeterReadings.FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new DomainException("Nie znaleziono odczytu.");

        var latest = await _db.MeterReadings
            .Where(r => r.MeterId == reading.MeterId)
            .OrderByDescending(r => r.ReadingDate)
            .FirstOrDefaultAsync();

        if (latest!.Id != reading.Id)
        {
            throw new DomainException("Można usunąć tylko najnowszy odczyt dla danego wodomierza.");
        }

        _db.MeterReadings.Remove(reading);
        await _db.SaveChangesAsync();
    }
}
