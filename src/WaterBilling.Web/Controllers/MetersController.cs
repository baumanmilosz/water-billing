using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaterBilling.Web.Models;
using WaterBilling.Web.Services;
using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Controllers;

public class MetersController : Controller
{
    private readonly IMeterService _meterService;
    private readonly ICustomerService _customerService;

    public MetersController(IMeterService meterService, ICustomerService customerService)
    {
        _meterService = meterService;
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        var meters = await _meterService.GetAllWithCustomerAsync();

        var model = meters.Select(m => new MeterListItemViewModel
        {
            Id = m.Id,
            SerialNumber = m.SerialNumber,
            ServiceAddress = m.ServiceAddress,
            InstalledOn = m.InstalledOn,
            CustomerName = m.Customer!.Name
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var meter = await _meterService.GetWithDetailsAsync(id);
        if (meter is null)
        {
            return NotFound();
        }

        var model = new MeterDetailsViewModel
        {
            Id = meter.Id,
            SerialNumber = meter.SerialNumber,
            ServiceAddress = meter.ServiceAddress,
            InstalledOn = meter.InstalledOn,
            CustomerId = meter.CustomerId,
            CustomerName = meter.Customer!.Name,
            Readings = meter.Readings.Select(r => new MeterReadingListItemViewModel
            {
                Id = r.Id,
                ReadingDate = r.ReadingDate,
                ReadingM3 = r.ReadingM3
            }).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = new MeterFormViewModel
        {
            Customers = await BuildCustomerSelectListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MeterFormViewModel model)
    {
        if (await _meterService.SerialNumberExistsAsync(model.SerialNumber))
        {
            ModelState.AddModelError(nameof(model.SerialNumber), "Wodomierz o tym numerze seryjnym już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            model.Customers = await BuildCustomerSelectListAsync();
            return View(model);
        }

        await _meterService.CreateAsync(new Meter
        {
            CustomerId = model.CustomerId,
            SerialNumber = model.SerialNumber,
            ServiceAddress = model.ServiceAddress,
            InstalledOn = model.InstalledOn
        });

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var meter = await _meterService.GetByIdAsync(id);
        if (meter is null)
        {
            return NotFound();
        }

        var model = new MeterFormViewModel
        {
            Id = meter.Id,
            CustomerId = meter.CustomerId,
            SerialNumber = meter.SerialNumber,
            ServiceAddress = meter.ServiceAddress,
            InstalledOn = meter.InstalledOn,
            Customers = await BuildCustomerSelectListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MeterFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (await _meterService.SerialNumberExistsAsync(model.SerialNumber, excludeId: id))
        {
            ModelState.AddModelError(nameof(model.SerialNumber), "Wodomierz o tym numerze seryjnym już istnieje.");
        }

        if (!ModelState.IsValid)
        {
            model.Customers = await BuildCustomerSelectListAsync();
            return View(model);
        }

        try
        {
            await _meterService.UpdateAsync(new Meter
            {
                Id = model.Id,
                CustomerId = model.CustomerId,
                SerialNumber = model.SerialNumber,
                ServiceAddress = model.ServiceAddress,
                InstalledOn = model.InstalledOn
            });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Customers = await BuildCustomerSelectListAsync();
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var meter = await _meterService.GetWithDetailsAsync(id);
        if (meter is null)
        {
            return NotFound();
        }

        return View(new MeterListItemViewModel
        {
            Id = meter.Id,
            SerialNumber = meter.SerialNumber,
            ServiceAddress = meter.ServiceAddress,
            InstalledOn = meter.InstalledOn,
            CustomerName = meter.Customer!.Name
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _meterService.DeleteAsync(id);
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> BuildCustomerSelectListAsync()
    {
        var customers = await _customerService.GetAllAsync();
        return customers
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToList();
    }
}
