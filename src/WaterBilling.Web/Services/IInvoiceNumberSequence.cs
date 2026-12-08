namespace WaterBilling.Web.Services;

/// <summary>
/// Wydzielone z BillingService, żeby logikę biznesową dało się testować bez żywego
/// Firebirda — dostawca sekwencji (SQL "NEXT VALUE FOR") to jedyna część IssueInvoiceAsync,
/// której nie da się uruchomić na EF Core InMemory provider używanym w testach.
/// </summary>
public interface IInvoiceNumberSequence
{
    Task<int> GetNextValueAsync();
}
