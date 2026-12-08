using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(ApplicationDbContext db)
    {
        if (await db.Customers.AnyAsync())
        {
            return;
        }

        var tariff = new Tariff
        {
            ValidFrom = new DateOnly(2026, 1, 1),
            WaterPricePerM3 = 6.50m,
            SewagePricePerM3 = 7.20m,
            MonthlyFee = 12.00m,
            VatRate = 0.08m
        };

        var customer1 = new Customer
        {
            Name = "Jan Kowalski",
            TaxId = "1234567890",
            Address = "ul. Polna 5, 00-001 Warszawa",
            IsActive = true,
            Meters =
            {
                new Meter
                {
                    SerialNumber = "WM-0001",
                    ServiceAddress = "ul. Polna 5, 00-001 Warszawa",
                    InstalledOn = new DateOnly(2024, 1, 15),
                    Readings =
                    {
                        new MeterReading { ReadingDate = new DateOnly(2026, 1, 1), ReadingM3 = 100.0m },
                        new MeterReading { ReadingDate = new DateOnly(2026, 2, 1), ReadingM3 = 112.5m },
                        new MeterReading { ReadingDate = new DateOnly(2026, 3, 1), ReadingM3 = 125.0m }
                    }
                }
            }
        };

        var customer2 = new Customer
        {
            Name = "Anna Nowak",
            TaxId = "0987654321",
            Address = "ul. Leśna 12, 00-002 Warszawa",
            IsActive = true,
            Meters =
            {
                new Meter
                {
                    SerialNumber = "WM-0002",
                    ServiceAddress = "ul. Leśna 12, 00-002 Warszawa",
                    InstalledOn = new DateOnly(2024, 3, 1),
                    Readings =
                    {
                        new MeterReading { ReadingDate = new DateOnly(2026, 1, 1), ReadingM3 = 50.0m },
                        new MeterReading { ReadingDate = new DateOnly(2026, 2, 1), ReadingM3 = 58.0m }
                    }
                }
            }
        };

        db.Tariffs.Add(tariff);
        db.Customers.AddRange(customer1, customer2);

        await db.SaveChangesAsync();
    }
}
