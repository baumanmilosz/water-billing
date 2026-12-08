using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public interface IBillingService
{
    Task<List<Invoice>> GetAllAsync();
    Task<Invoice?> GetByIdAsync(int id);

    /// <summary>
    /// Issues an invoice for the given meter covering [periodFrom, periodTo] (inclusive).
    /// Throws <see cref="DomainException"/> if the meter doesn't exist, the period overlaps
    /// an existing invoice for the same meter, or no tariff applies to the period.
    /// </summary>
    Task<Invoice> IssueInvoiceAsync(int meterId, DateOnly periodFrom, DateOnly periodTo);
}
