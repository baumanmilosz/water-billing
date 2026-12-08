using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaterBilling.Web.Services;
using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Controllers;

public class InvoicesController : Controller
{
    private readonly IBillingService _billingService;
    private readonly IMeterService _meterService;

    public InvoicesController(IBillingService billingService, IMeterService meterService)
    {
        _billingService = billingService;
        _meterService = meterService;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _billingService.GetAllAsync();

        var model = invoices.Select(i => new InvoiceListItemViewModel
        {
            Id = i.Id,
            Number = i.Number,
            CustomerName = i.Customer!.Name,
            MeterSerialNumber = i.Meter!.SerialNumber,
            PeriodFrom = i.PeriodFrom,
            PeriodTo = i.PeriodTo,
            IssueDate = i.IssueDate,
            Status = i.Status,
            Gross = i.Gross
        }).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var invoice = await _billingService.GetByIdAsync(id);
        if (invoice is null)
        {
            return NotFound();
        }

        var model = new InvoiceDetailsViewModel
        {
            Id = invoice.Id,
            Number = invoice.Number,
            CustomerName = invoice.Customer!.Name,
            MeterSerialNumber = invoice.Meter!.SerialNumber,
            PeriodFrom = invoice.PeriodFrom,
            PeriodTo = invoice.PeriodTo,
            IssueDate = invoice.IssueDate,
            Status = invoice.Status,
            Net = invoice.Net,
            Vat = invoice.Vat,
            Gross = invoice.Gross,
            Lines = invoice.Lines.Select(l => new InvoiceLineItemViewModel
            {
                Description = l.Description,
                Quantity = l.Quantity,
                Unit = l.Unit,
                UnitNetPrice = l.UnitNetPrice,
                VatRate = l.VatRate,
                Net = l.Net,
                Vat = l.Vat,
                Gross = l.Gross
            }).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> Issue()
    {
        // Domyślny okres: poprzedni pełny miesiąc kalendarzowy — typowy cykl rozliczeniowy.
        var firstDayOfCurrentMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var defaultPeriodFrom = firstDayOfCurrentMonth.AddMonths(-1);
        var defaultPeriodTo = firstDayOfCurrentMonth.AddDays(-1);

        return View(new InvoiceIssueFormViewModel
        {
            PeriodFrom = defaultPeriodFrom,
            PeriodTo = defaultPeriodTo,
            Meters = await BuildMeterSelectListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Issue(InvoiceIssueFormViewModel model)
    {
        if (model.PeriodTo < model.PeriodFrom)
        {
            ModelState.AddModelError(nameof(model.PeriodTo), "Koniec okresu nie może być wcześniejszy niż jego początek.");
        }

        if (!ModelState.IsValid)
        {
            model.Meters = await BuildMeterSelectListAsync();
            return View(model);
        }

        try
        {
            var invoice = await _billingService.IssueInvoiceAsync(model.MeterId, model.PeriodFrom, model.PeriodTo);
            return RedirectToAction(nameof(Details), new { id = invoice.Id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Meters = await BuildMeterSelectListAsync();
            return View(model);
        }
    }

    private async Task<List<SelectListItem>> BuildMeterSelectListAsync()
    {
        var meters = await _meterService.GetAllWithCustomerAsync();
        return meters
            .Select(m => new SelectListItem($"{m.SerialNumber} — {m.Customer!.Name}", m.Id.ToString()))
            .ToList();
    }
}
