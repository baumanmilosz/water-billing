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
        // This is the one method in the whole project you're writing yourself. Everything
        // else (controllers, other services, views) already calls into this signature, so
        // once it's implemented the "Wystaw fakturę" flow in the UI lights up end-to-end.
        //
        // Below is the algorithm broken into steps, with hints on which EF Core/LINQ shapes
        // to reach for at each one. Nothing here is a trick — it's a direct translation of
        // the business rules from the spec. Work top to bottom; each step builds on the last.
        //
        // STEP 1 — Load the meter.
        //   _db.Meters.Include(m => m.Customer).FirstOrDefaultAsync(...)
        //   If it doesn't exist: throw new DomainException("...").
        //   You'll need meter.CustomerId for the invoice, and meter.Id for everything else.
        //
        // STEP 2 — Reject overlapping periods for this meter.
        //   Query _db.Invoices.Where(i => i.MeterId == meterId) and check whether any existing
        //   invoice's [PeriodFrom, PeriodTo] overlaps the new [periodFrom, periodTo].
        //   Two closed ranges [a1,a2] and [b1,b2] overlap iff a1 <= b2 && b1 <= a2 — if any
        //   match, throw DomainException.
        //
        // STEP 3 — Resolve the applicable tariff.
        //   "latest Tariff with ValidFrom <= PeriodTo" — order by ValidFrom descending, take
        //   the first match. If none exists, throw DomainException (no tariff covers this
        //   period at all).
        //
        // STEP 4 — Compute consumption.
        //   lastInPeriod  = the reading with the greatest ReadingDate <= periodTo
        //   lastBefore    = the reading with the greatest ReadingDate <  periodFrom
        //   consumption   = lastInPeriod.ReadingM3 - lastBefore.ReadingM3
        //                   (if lastBefore doesn't exist, treat its reading as 0 — this is
        //                   the meter's first-ever billed period)
        //   If lastInPeriod doesn't exist, there's nothing to bill — throw DomainException.
        //
        // STEP 5 — Build the invoice lines (water, sewage, subscription).
        //   - water:        Quantity = consumption,                Unit = "m3", UnitNetPrice = tariff.WaterPricePerM3
        //   - sewage:       Quantity = consumption,                Unit = "m3", UnitNetPrice = tariff.SewagePricePerM3
        //   - subscription: Quantity = liczba miesięcy w okresie,   Unit = "msc", UnitNetPrice = tariff.MonthlyFee
        //     (liczba miesięcy: for an MVP, a reasonable definition is the inclusive month
        //     count between periodFrom and periodTo — decide on one and be consistent)
        //   For each line: VatRate = tariff.VatRate,
        //                  Net   = Math.Round(Quantity * UnitNetPrice, 2),
        //                  Vat   = Math.Round(Net * VatRate, 2),
        //                  Gross = Net + Vat
        //   (rounding happens per line, not once on the invoice total — that's the spec'd rule)
        //
        // STEP 6 — Sum the invoice-level Net/Vat/Gross from the three lines.
        //
        // STEP 7 — Generate the invoice number and persist, inside a transaction.
        //   A transaction is already started below. Inside it:
        //     - fetch the next sequence value with the helper already provided:
        //       var n = await GetNextInvoiceSequenceValueAsync();
        //     - format it as "FV/{n}/{MM}/{yyyy}" using today's date (IssueDate)
        //     - construct the Invoice with Status = InvoiceStatus.Issued, add it (with its
        //       Lines) to _db.Invoices, SaveChangesAsync, then commit.
        //
        // Note on the transaction: if anything throws before CommitAsync() is reached, the
        // `await using` disposal below rolls the transaction back automatically — you don't
        // need an explicit try/catch/rollback for that to work, though some teams prefer the
        // explicit version for readability. Either is defensible; this file uses the implicit
        // form to keep the happy path visible.

        await using var transaction = await _db.Database.BeginTransactionAsync();

        throw new NotImplementedException(
            "Implement the billing algorithm described above, then remove this line.");

        // await transaction.CommitAsync();
        // return invoice;
    }

    /// <summary>
    /// Reads the next value from the INVOICE_NUMBER_SEQ Firebird sequence (created in the
    /// AddInvoiceNumberSequence migration). This is Firebird-specific SQL syntax, not billing
    /// logic, so it's provided rather than left as an exercise.
    /// The AS \"Value\" alias is required: EF Core's SqlQuery&lt;T&gt; wraps raw SQL in a derived
    /// table and always selects a column literally named "Value" from it — verified by trial
    /// and error against this provider, since Firebird (unlike SQL Server/Postgres) also
    /// requires every derived-table column to be explicitly named.
    /// </summary>
    private async Task<int> GetNextInvoiceSequenceValueAsync()
    {
        return await _db.Database
            .SqlQuery<int>($"SELECT NEXT VALUE FOR INVOICE_NUMBER_SEQ AS \"Value\" FROM RDB$DATABASE")
            .SingleAsync();
    }
}
