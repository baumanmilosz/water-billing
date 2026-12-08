using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Services;

public class CustomerService : ICustomerService
{
    private readonly ApplicationDbContext _db;

    public CustomerService(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<List<Customer>> GetAllAsync() =>
        _db.Customers.AsNoTracking()
            .Include(c => c.Meters)
            .OrderBy(c => c.Name)
            .ToListAsync();

    public Task<Customer?> GetByIdAsync(int id) =>
        _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public Task<Customer?> GetWithMetersAsync(int id) =>
        _db.Customers.AsNoTracking()
            .Include(c => c.Meters)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task CreateAsync(Customer customer)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        var existing = await _db.Customers.FirstOrDefaultAsync(c => c.Id == customer.Id)
            ?? throw new DomainException("Nie znaleziono klienta.");

        existing.Name = customer.Name;
        existing.TaxId = customer.TaxId;
        existing.Address = customer.Address;
        existing.IsActive = customer.IsActive;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new DomainException("Nie znaleziono klienta.");

        _db.Customers.Remove(existing);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new DomainException("Nie można usunąć klienta, który ma przypisane wodomierze.");
        }
    }
}
