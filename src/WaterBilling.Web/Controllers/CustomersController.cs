using Microsoft.AspNetCore.Mvc;
using WaterBilling.Web.Models;
using WaterBilling.Web.Services;
using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Controllers;

public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _customerService.GetAllAsync();

        var model = customers.Select(c => new CustomerListItemViewModel
        {
            Id = c.Id,
            Name = c.Name,
            TaxId = c.TaxId,
            Address = c.Address,
            IsActive = c.IsActive,
            MeterCount = c.Meters.Count
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await _customerService.GetWithMetersAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        var model = new CustomerDetailsViewModel
        {
            Id = customer.Id,
            Name = customer.Name,
            TaxId = customer.TaxId,
            Address = customer.Address,
            IsActive = customer.IsActive,
            Meters = customer.Meters.Select(m => new MeterListItemViewModel
            {
                Id = m.Id,
                SerialNumber = m.SerialNumber,
                ServiceAddress = m.ServiceAddress,
                InstalledOn = m.InstalledOn,
                CustomerName = customer.Name
            }).ToList()
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new CustomerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _customerService.CreateAsync(new Customer
        {
            Name = model.Name,
            TaxId = model.TaxId,
            Address = model.Address,
            IsActive = model.IsActive
        });

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return View(new CustomerFormViewModel
        {
            Id = customer.Id,
            Name = customer.Name,
            TaxId = customer.TaxId,
            Address = customer.Address,
            IsActive = customer.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _customerService.UpdateAsync(new Customer
            {
                Id = model.Id,
                Name = model.Name,
                TaxId = model.TaxId,
                Address = model.Address,
                IsActive = model.IsActive
            });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _customerService.GetWithMetersAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return View(new CustomerListItemViewModel
        {
            Id = customer.Id,
            Name = customer.Name,
            TaxId = customer.TaxId,
            Address = customer.Address,
            IsActive = customer.IsActive,
            MeterCount = customer.Meters.Count
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _customerService.DeleteAsync(id);
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }

        return RedirectToAction(nameof(Index));
    }
}
