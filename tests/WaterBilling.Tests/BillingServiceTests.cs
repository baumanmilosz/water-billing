using WaterBilling.Web.Models;
using WaterBilling.Web.Services;

namespace WaterBilling.Tests;

public class BillingServiceTests : DatabaseTestBase
{
    private readonly BillingService _sut;
    private readonly int _meterId;

    public BillingServiceTests()
    {
        _sut = new BillingService(Db, new FakeInvoiceNumberSequence());

        var customer = new Customer { Name = "Jan Kowalski", TaxId = "123", Address = "Polna 5" };
        var meter = new Meter
        {
            SerialNumber = "WM-TEST",
            ServiceAddress = "Polna 5",
            InstalledOn = new DateOnly(2025, 1, 1),
            Customer = customer
        };
        Db.Customers.Add(customer);
        Db.Meters.Add(meter);
        Db.SaveChanges();
        _meterId = meter.Id;

        Db.Tariffs.Add(new Tariff
        {
            ValidFrom = new DateOnly(2026, 1, 1),
            WaterPricePerM3 = 6.50m,
            SewagePricePerM3 = 7.20m,
            MonthlyFee = 12.00m,
            VatRate = 0.08m
        });

        Db.MeterReadings.AddRange(
            new MeterReading { MeterId = _meterId, ReadingDate = new DateOnly(2026, 1, 1), ReadingM3 = 100.0m },
            new MeterReading { MeterId = _meterId, ReadingDate = new DateOnly(2026, 2, 1), ReadingM3 = 112.5m },
            new MeterReading { MeterId = _meterId, ReadingDate = new DateOnly(2026, 3, 1), ReadingM3 = 125.0m }
        );
        Db.SaveChanges();
    }

    [Fact]
    public async Task IssueInvoiceAsync_ComputesConsumptionAndRoundsLinesIndependently()
    {
        var invoice = await _sut.IssueInvoiceAsync(_meterId, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));

        // zużycie = odczyt z 2026-02-01 (112.5) minus odczyt z 2026-01-01 (100.0) = 12.5 m3
        var water = Assert.Single(invoice.Lines, l => l.Description == "Woda");
        Assert.Equal(12.5m, water.Quantity);
        Assert.Equal(81.25m, water.Net);
        Assert.Equal(6.50m, water.Vat);
        Assert.Equal(87.75m, water.Gross);

        var sewage = Assert.Single(invoice.Lines, l => l.Description == "Ścieki");
        Assert.Equal(90.00m, sewage.Net);
        Assert.Equal(7.20m, sewage.Vat);
        Assert.Equal(97.20m, sewage.Gross);

        var subscription = Assert.Single(invoice.Lines, l => l.Description == "Abonament");
        Assert.Equal(1m, subscription.Quantity); // jeden miesiąc kalendarzowy w okresie
        Assert.Equal(12.00m, subscription.Net);
        Assert.Equal(0.96m, subscription.Vat);
        Assert.Equal(12.96m, subscription.Gross);

        Assert.Equal(183.25m, invoice.Net);
        Assert.Equal(14.66m, invoice.Vat);
        Assert.Equal(197.91m, invoice.Gross);
        Assert.Equal(InvoiceStatus.Issued, invoice.Status);
        Assert.StartsWith("FV/", invoice.Number);
    }

    [Fact]
    public async Task IssueInvoiceAsync_SelectsLatestApplicableTariff()
    {
        // taryfa obowiązująca od połowy lutego — powinna wygrać dla faktury kończącej się 28 lutego
        Db.Tariffs.Add(new Tariff
        {
            ValidFrom = new DateOnly(2026, 2, 15),
            WaterPricePerM3 = 7.00m,
            SewagePricePerM3 = 7.20m,
            MonthlyFee = 12.00m,
            VatRate = 0.08m
        });
        Db.SaveChanges();

        var invoice = await _sut.IssueInvoiceAsync(_meterId, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));

        var water = Assert.Single(invoice.Lines, l => l.Description == "Woda");
        Assert.Equal(7.00m, water.UnitNetPrice);
    }

    [Fact]
    public async Task IssueInvoiceAsync_Throws_WhenPeriodOverlapsExistingInvoice()
    {
        await _sut.IssueInvoiceAsync(_meterId, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));

        await Assert.ThrowsAsync<DomainException>(() =>
            _sut.IssueInvoiceAsync(_meterId, new DateOnly(2026, 2, 15), new DateOnly(2026, 3, 15)));
    }

    [Fact]
    public async Task IssueInvoiceAsync_Throws_WhenNoTariffAppliesToThePeriod()
    {
        await Assert.ThrowsAsync<DomainException>(() =>
            _sut.IssueInvoiceAsync(_meterId, new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 31)));
    }

    [Fact]
    public async Task IssueInvoiceAsync_Throws_WhenMeterHasNoReadingsInPeriod()
    {
        var otherMeter = new Meter
        {
            SerialNumber = "WM-NOREADINGS",
            ServiceAddress = "Polna 5",
            InstalledOn = new DateOnly(2025, 1, 1),
            CustomerId = Db.Customers.Single().Id
        };
        Db.Meters.Add(otherMeter);
        Db.SaveChanges();

        await Assert.ThrowsAsync<DomainException>(() =>
            _sut.IssueInvoiceAsync(otherMeter.Id, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28)));
    }

    [Fact]
    public async Task IssueInvoiceAsync_Throws_WhenMeterDoesNotExist()
    {
        await Assert.ThrowsAsync<DomainException>(() =>
            _sut.IssueInvoiceAsync(meterId: 999, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28)));
    }
}
