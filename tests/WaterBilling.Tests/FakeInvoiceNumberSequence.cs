using WaterBilling.Web.Services;

namespace WaterBilling.Tests;

/// <summary>
/// Zastępuje FirebirdInvoiceNumberSequence w testach — bez tego BillingService wymagałby
/// żywego Firebirda tylko po to, żeby pobrać kolejną liczbę z sekwencji.
/// </summary>
public class FakeInvoiceNumberSequence : IInvoiceNumberSequence
{
    private int _next = 1;

    public Task<int> GetNextValueAsync() => Task.FromResult(_next++);
}
