using System.Globalization;
using FirebirdSql.EntityFrameworkCore.Firebird.Extensions;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;
using WaterBilling.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options => options
    .UseFirebird(builder.Configuration.GetConnectionString("WaterBilling"))
    .UseUpperSnakeCaseNamingConvention());

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IMeterService, MeterService>();
builder.Services.AddScoped<IMeterReadingService, MeterReadingService>();
builder.Services.AddScoped<IInvoiceNumberSequence, FirebirdInvoiceNumberSequence>();
builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    await SeedData.EnsureSeededAsync(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// UI texts are hard-coded Polish strings in the Razor views, but number/date parsing
// must stay culture-invariant: an HTML5 <input type="number"> always submits values
// with a dot decimal separator regardless of page language, while the server's
// CurrentCulture (inherited from the OS locale, e.g. pl-PL) parses "," as the
// separator and "." would otherwise fail model binding.
var invariantCulture = new RequestCulture(CultureInfo.InvariantCulture);
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = invariantCulture,
    SupportedCultures = [CultureInfo.InvariantCulture],
    SupportedUICultures = [CultureInfo.InvariantCulture]
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customers}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
