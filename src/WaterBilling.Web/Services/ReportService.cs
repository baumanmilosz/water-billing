using Dapper;
using FirebirdSql.Data.FirebirdClient;
using WaterBilling.Web.Models;
using WaterBilling.Web.ViewModels;

namespace WaterBilling.Web.Services;

/// <summary>
/// Jedyne miejsce w projekcie sięgające po dane przez surowe SQL (Dapper) zamiast EF Core —
/// dla raportu agregującego, gdzie czytelny ręcznie napisany SQL jest prostszy niż
/// odpowiadający mu LINQ przez EF.
/// </summary>
public class ReportService : IReportService
{
    private const string ConnectionStringName = "WaterBilling";

    private readonly IConfiguration _configuration;

    public ReportService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<MonthlyReportRowViewModel>> GetMonthlyConsumptionAndGrossAsync()
    {
        // Zużycie liczymy tylko z pozycji "Woda" (a nie "Woda" + "Ścieki" razem), bo obie mają
        // tę samą Quantity (to samo zużycie w m3, tylko inna cena) — sumowanie obu podwoiłoby
        // wynik. Dołączając tylko do linii "Woda" (jedna na fakturę), SUM(i.Gross) też liczy
        // brutto faktury dokładnie raz, a nie trzykrotnie (raz na każdą z 3 linii faktury).
        const string sql = """
            SELECT
                c."ID" AS "CustomerId",
                c."NAME" AS "CustomerName",
                EXTRACT(YEAR FROM i."PERIOD_FROM") AS "Year",
                EXTRACT(MONTH FROM i."PERIOD_FROM") AS "Month",
                SUM(water."QUANTITY") AS "ConsumptionM3",
                SUM(i."GROSS") AS "GrossTotal"
            FROM "CUSTOMERS" c
            JOIN "INVOICES" i ON i."CUSTOMER_ID" = c."ID"
            JOIN "INVOICE_LINES" water ON water."INVOICE_ID" = i."ID" AND water."DESCRIPTION" = 'Woda'
            WHERE i."STATUS" = @IssuedStatus
            GROUP BY c."ID", c."NAME", EXTRACT(YEAR FROM i."PERIOD_FROM"), EXTRACT(MONTH FROM i."PERIOD_FROM")
            ORDER BY c."NAME", "Year", "Month"
            """;

        await using var connection = new FbConnection(_configuration.GetConnectionString(ConnectionStringName));

        var rows = await connection.QueryAsync<MonthlyReportRowViewModel>(
            sql,
            new { IssuedStatus = (int)InvoiceStatus.Issued });

        return rows.ToList();
    }
}
