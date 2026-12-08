using Microsoft.AspNetCore.Mvc;
using WaterBilling.Web.Models;
using WaterBilling.Web.Services;
using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Controllers;

public class MeterReadingsController : Controller
{
    private readonly IMeterReadingService _readingService;
    private readonly IMeterService _meterService;

    public MeterReadingsController(IMeterReadingService readingService, IMeterService meterService)
    {
        _readingService = readingService;
        _meterService = meterService;
    }

    public async Task<IActionResult> Create(int meterId)
    {
        var meter = await _meterService.GetByIdAsync(meterId);
        if (meter is null)
        {
            return NotFound();
        }

        return View(new MeterReadingFormViewModel
        {
            MeterId = meter.Id,
            MeterSerialNumber = meter.SerialNumber
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MeterReadingFormViewModel model)
    {
        var meter = await _meterService.GetByIdAsync(model.MeterId);
        if (meter is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.MeterSerialNumber = meter.SerialNumber;
            return View(model);
        }

        try
        {
            await _readingService.CreateAsync(new MeterReading
            {
                MeterId = model.MeterId,
                ReadingDate = model.ReadingDate,
                ReadingM3 = model.ReadingM3
            });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.MeterSerialNumber = meter.SerialNumber;
            return View(model);
        }

        return RedirectToAction("Details", "Meters", new { id = model.MeterId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int meterId)
    {
        try
        {
            await _readingService.DeleteAsync(id);
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Details", "Meters", new { id = meterId });
    }
}
