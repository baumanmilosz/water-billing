using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;

namespace WaterBilling.Web.Services;

public class FirebirdInvoiceNumberSequence : IInvoiceNumberSequence
{
    private readonly ApplicationDbContext _db;

    public FirebirdInvoiceNumberSequence(ApplicationDbContext db)
    {
        _db = db;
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
    public async Task<int> GetNextValueAsync()
    {
        return await _db.Database
            .SqlQuery<int>($"SELECT NEXT VALUE FOR INVOICE_NUMBER_SEQ AS \"Value\" FROM RDB$DATABASE")
            .SingleAsync();
    }
}
