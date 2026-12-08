using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaterBilling.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInvoiceNumberSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE SEQUENCE INVOICE_NUMBER_SEQ START WITH 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SEQUENCE INVOICE_NUMBER_SEQ;");
        }
    }
}
