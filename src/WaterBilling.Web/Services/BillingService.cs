using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public class BillingService : IBillingService
{
    private readonly ApplicationDbContext _db;

    public BillingService(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<Invoice>> GetAllAsync() =>
        _db.Invoices.AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.Meter)
            .OrderByDescending(i => i.IssueDate)
            .ToListAsync();

    public Task<Invoice?> GetByIdAsync(int id) =>
        _db.Invoices.AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.Meter)
            .Include(i => i.Lines)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<Invoice> IssueInvoiceAsync(int meterId, DateOnly periodFrom, DateOnly periodTo)
    {
        // Cała metoda działa w jednej transakcji — jeśli cokolwiek rzuci wyjątek przed
        // CommitAsync() na końcu, `await using` przy dispose sam wykona rollback.
        await using var transaction = await _db.Database.BeginTransactionAsync();

        // KROK 1 — wczytaj wodomierz razem z klientem (meter.CustomerId trafi na fakturę).
        var meter = await _db.Meters
            .Include(m => m.Customer)
            .FirstOrDefaultAsync(m => m.Id == meterId)
            ?? throw new DomainException("Nie znaleziono wodomierza.");

        // KROK 2 — odrzuć nakładające się okresy dla tego wodomierza.
        // Dwa domknięte przedziały [a1,a2] i [b1,b2] nakładają się, gdy a1 <= b2 && b1 <= a2.
        var hasOverlap = await _db.Invoices
            .Where(i => i.MeterId == meterId)
            .AnyAsync(i => i.PeriodFrom <= periodTo && periodFrom <= i.PeriodTo);

        if (hasOverlap)
        {
            throw new DomainException("Okres faktury nakłada się z istniejącą fakturą dla tego wodomierza.");
        }

        // KROK 3 — wybierz obowiązującą taryfę: najnowsza z ValidFrom <= PeriodTo.
        var tariff = await _db.Tariffs
            .Where(t => t.ValidFrom <= periodTo)
            .OrderByDescending(t => t.ValidFrom)
            .FirstOrDefaultAsync()
            ?? throw new DomainException("Brak taryfy obowiązującej dla podanego okresu.");

        // KROK 4 — policz zużycie: ostatni odczyt w okresie minus ostatni odczyt przed okresem.
        var lastInPeriod = await _db.MeterReadings
            .Where(r => r.MeterId == meterId && r.ReadingDate <= periodTo)
            .OrderByDescending(r => r.ReadingDate)
            .FirstOrDefaultAsync()
            ?? throw new DomainException("Brak odczytów dla tego wodomierza w podanym okresie.");

        var lastBefore = await _db.MeterReadings
            .Where(r => r.MeterId == meterId && r.ReadingDate < periodFrom)
            .OrderByDescending(r => r.ReadingDate)
            .FirstOrDefaultAsync();

        // Brak odczytu przed okresem = to pierwszy rozliczany okres dla tego wodomierza,
        // więc punktem startowym jest 0.
        var consumption = lastInPeriod.ReadingM3 - (lastBefore?.ReadingM3 ?? 0m);

        // KROK 5 — zbuduj pozycje faktury (woda, ścieki, abonament), każda zaokrąglona osobno.
        // Liczba miesięcy: przyjmuję liczbę miesięcy kalendarzowych włącznie między
        // periodFrom i periodTo (np. 2026-01-01..2026-01-31 = 1, 2026-01-01..2026-03-01 = 3).
        var monthsInPeriod = ((periodTo.Year - periodFrom.Year) * 12) + (periodTo.Month - periodFrom.Month) + 1;

        InvoiceLine BuildLine(string description, decimal quantity, string unit, decimal unitNetPrice)
        {
            var net = Math.Round(quantity * unitNetPrice, 2);
            var vat = Math.Round(net * tariff.VatRate, 2);

            return new InvoiceLine
            {
                Description = description,
                Quantity = quantity,
                Unit = unit,
                UnitNetPrice = unitNetPrice,
                VatRate = tariff.VatRate,
                Net = net,
                Vat = vat,
                Gross = net + vat
            };
        }

        var lines = new List<InvoiceLine>
        {
            BuildLine("Woda", consumption, "m3", tariff.WaterPricePerM3),
            BuildLine("Ścieki", consumption, "m3", tariff.SewagePricePerM3),
            BuildLine("Abonament", monthsInPeriod, "msc", tariff.MonthlyFee)
        };

        // KROK 6 — zsumuj Net/Vat/Gross faktury z trzech pozycji.
        var totalNet = lines.Sum(l => l.Net);
        var totalVat = lines.Sum(l => l.Vat);
        var totalGross = lines.Sum(l => l.Gross);

        // KROK 7 — numer faktury z sekwencji Firebirda i zapis całości w tej samej transakcji.
        var sequenceValue = await GetNextInvoiceSequenceValueAsync();
        var issueDate = DateOnly.FromDateTime(DateTime.Today);
        var number = $"FV/{sequenceValue}/{issueDate:MM}/{issueDate:yyyy}";

        var invoice = new Invoice
        {
            Number = number,
            CustomerId = meter.CustomerId,
            MeterId = meter.Id,
            PeriodFrom = periodFrom,
            PeriodTo = periodTo,
            IssueDate = issueDate,
            Status = InvoiceStatus.Issued,
            Net = totalNet,
            Vat = totalVat,
            Gross = totalGross,
            Lines = lines
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return invoice;
    }

    /// <summary>
    /// Pobiera kolejną wartość z sekwencji Firebirda INVOICE_NUMBER_SEQ (utworzonej w migracji
    /// AddInvoiceNumberSequence). To czysto Firebirdowa składnia SQL, nie logika biznesowa,
    /// dlatego jest gotowa, a nie zostawiona jako ćwiczenie.
    /// Alias AS \"Value\" jest konieczny: SqlQuery&lt;T&gt; w EF Core opakowuje surowe SQL w
    /// tabelę pochodną i zawsze wybiera z niej kolumnę nazwaną dosłownie "Value" — sprawdzone
    /// empirycznie dla tego providera, bo Firebird (w odróżnieniu od SQL Servera/Postgresa)
    /// dodatkowo wymaga, żeby każda kolumna w tabeli pochodnej miała jawnie podaną nazwę.
    /// </summary>
    private async Task<int> GetNextInvoiceSequenceValueAsync()
    {
        return await _db.Database
            .SqlQuery<int>($"SELECT NEXT VALUE FOR INVOICE_NUMBER_SEQ AS \"Value\" FROM RDB$DATABASE")
            .SingleAsync();
    }
}
