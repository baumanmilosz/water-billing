using WaterBilling.Web.Models;
using WaterBilling.Web.Services;

namespace WaterBilling.Tests;

public class MeterReadingServiceTests : DatabaseTestBase
{
    private readonly MeterReadingService _sut;
    private readonly int _meterId;

    public MeterReadingServiceTests()
    {
        _sut = new MeterReadingService(Db);

        var customer = new Customer { Name = "Test", TaxId = "123", Address = "Testowa 1" };
        var meter = new Meter
        {
            SerialNumber = "WM-TEST",
            ServiceAddress = "Testowa 1",
            InstalledOn = new DateOnly(2025, 1, 1),
            Customer = customer
        };
        Db.Customers.Add(customer);
        Db.Meters.Add(meter);
        Db.SaveChanges();

        _meterId = meter.Id;

        Db.MeterReadings.Add(new MeterReading
        {
            MeterId = _meterId,
            ReadingDate = new DateOnly(2026, 2, 1),
            ReadingM3 = 100m
        });
        Db.SaveChanges();
    }

    [Theory]
    [InlineData(2026, 1, 15)] // wcześniejsza data
    [InlineData(2026, 2, 1)]  // ta sama data co poprzedni odczyt
    public async Task CreateAsync_Throws_WhenDateIsNotAfterPrevious(int year, int month, int day)
    {
        var reading = new MeterReading
        {
            MeterId = _meterId,
            ReadingDate = new DateOnly(year, month, day),
            ReadingM3 = 150m
        };

        await Assert.ThrowsAsync<DomainException>(() => _sut.CreateAsync(reading));
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenValueIsLowerThanPrevious()
    {
        var reading = new MeterReading
        {
            MeterId = _meterId,
            ReadingDate = new DateOnly(2026, 3, 1),
            ReadingM3 = 90m // niżej niż poprzedni odczyt (100)
        };

        await Assert.ThrowsAsync<DomainException>(() => _sut.CreateAsync(reading));
    }

    [Fact]
    public async Task CreateAsync_Succeeds_WhenDateAndValueAdvance()
    {
        var reading = new MeterReading
        {
            MeterId = _meterId,
            ReadingDate = new DateOnly(2026, 3, 1),
            ReadingM3 = 112.5m
        };

        await _sut.CreateAsync(reading);

        var readings = await _sut.GetByMeterIdAsync(_meterId);
        Assert.Equal(2, readings.Count);
        Assert.Contains(readings, r => r.ReadingM3 == 112.5m);
    }
}
