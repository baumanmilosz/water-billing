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
        // To jest jedyna metoda w całym projekcie, którą piszesz samodzielnie. Wszystko inne
        // (kontrolery, pozostałe serwisy, widoki) już woła tę sygnaturę, więc jak ją
        // zaimplementujesz, przepływ "Wystaw fakturę" w UI zadziała od A do Z.
        //
        // Poniżej algorytm rozbity na kroki, z podpowiedziami jakiego kształtu EF Core/LINQ
        // użyć w każdym z nich. Nic tu nie jest podchwytliwe — to bezpośrednie tłumaczenie
        // reguł biznesowych ze specyfikacji. Pracuj od góry do dołu, każdy krok bazuje na
        // poprzednim.
        //
        // KROK 1 — Wczytaj wodomierz.
        //   _db.Meters.Include(m => m.Customer).FirstOrDefaultAsync(...)
        //   Jeśli nie istnieje: throw new DomainException("...").
        //   Będziesz potrzebować meter.CustomerId do faktury oraz meter.Id do reszty.
        //
        // KROK 2 — Odrzuć nakładające się okresy dla tego wodomierza.
        //   Zapytaj _db.Invoices.Where(i => i.MeterId == meterId) i sprawdź, czy [PeriodFrom,
        //   PeriodTo] którejś istniejącej faktury nakłada się na nowy [periodFrom, periodTo].
        //   Dwa domknięte przedziały [a1,a2] i [b1,b2] nakładają się wtedy i tylko wtedy, gdy
        //   a1 <= b2 && b1 <= a2 — jeśli znajdziesz dopasowanie, rzuć DomainException.
        //
        // KROK 3 — Wybierz obowiązującą taryfę.
        //   "najnowsza Tariff z ValidFrom <= PeriodTo" — posortuj malejąco po ValidFrom,
        //   weź pierwszy wynik. Jeśli żadna nie pasuje, rzuć DomainException (żadna taryfa
        //   w ogóle nie obejmuje tego okresu).
        //
        // KROK 4 — Policz zużycie.
        //   lastInPeriod  = odczyt o największej ReadingDate <= periodTo
        //   lastBefore    = odczyt o największej ReadingDate <  periodFrom
        //   consumption   = lastInPeriod.ReadingM3 - lastBefore.ReadingM3
        //                   (jeśli lastBefore nie istnieje, traktuj jego odczyt jako 0 — to
        //                   pierwszy rozliczany okres dla tego wodomierza)
        //   Jeśli lastInPeriod nie istnieje, nie ma czego fakturować — rzuć DomainException.
        //
        // KROK 5 — Zbuduj pozycje faktury (woda, ścieki, abonament).
        //   - woda:      Quantity = consumption,              Unit = "m3",  UnitNetPrice = tariff.WaterPricePerM3
        //   - ścieki:    Quantity = consumption,              Unit = "m3",  UnitNetPrice = tariff.SewagePricePerM3
        //   - abonament: Quantity = liczba miesięcy w okresie, Unit = "msc", UnitNetPrice = tariff.MonthlyFee
        //     (liczba miesięcy: dla MVP sensowna definicja to liczba miesięcy włącznie
        //     pomiędzy periodFrom i periodTo — zdecyduj się na jedną definicję i trzymaj się
        //     jej konsekwentnie)
        //   Dla każdej pozycji: VatRate = tariff.VatRate,
        //                       Net   = Math.Round(Quantity * UnitNetPrice, 2),
        //                       Vat   = Math.Round(Net * VatRate, 2),
        //                       Gross = Net + Vat
        //   (zaokrąglenie dzieje się per pozycja, nie raz na sumie faktury — tak mówi spec)
        //
        // KROK 6 — Zsumuj Net/Vat/Gross faktury z trzech pozycji.
        //
        // KROK 7 — Wygeneruj numer faktury i zapisz całość, wewnątrz transakcji.
        //   Transakcja jest już otwarta poniżej. Wewnątrz niej:
        //     - pobierz kolejną wartość z sekwencji gotowym helperem:
        //       var n = await GetNextInvoiceSequenceValueAsync();
        //     - sformatuj jako "FV/{n}/{MM}/{yyyy}", używając dzisiejszej daty (IssueDate)
        //     - zbuduj Invoice ze Status = InvoiceStatus.Issued, dodaj go (wraz z Lines) do
        //       _db.Invoices, SaveChangesAsync, a na końcu commit.
        //
        // Uwaga co do transakcji: jeśli coś rzuci wyjątek przed dotarciem do CommitAsync(),
        // `await using` poniżej sam wykona rollback przy dispose — nie potrzeba do tego
        // jawnego try/catch/rollback, choć część zespołów woli jawną wersję dla czytelności.
        // Obie są uzasadnione; ten plik używa wersji niejawnej, żeby "happy path" był
        // czytelny bez dodatkowego zagnieżdżenia.

        await using var transaction = await _db.Database.BeginTransactionAsync();

        throw new NotImplementedException(
            "Zaimplementuj algorytm opisany powyżej, a potem usuń tę linię.");

        // await transaction.CommitAsync();
        // return invoice;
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
