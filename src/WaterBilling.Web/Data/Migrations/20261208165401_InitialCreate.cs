using System;
using FirebirdSql.EntityFrameworkCore.Firebird.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaterBilling.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CUSTOMERS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    NAME = table.Column<string>(type: "VARCHAR(200)", maxLength: 200, nullable: false),
                    TAX_ID = table.Column<string>(type: "VARCHAR(20)", maxLength: 20, nullable: false),
                    ADDRESS = table.Column<string>(type: "VARCHAR(300)", maxLength: 300, nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "BOOLEAN", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CUSTOMERS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TARIFFS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    VALID_FROM = table.Column<DateOnly>(type: "DATE", nullable: false),
                    WATER_PRICE_PER_M3 = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    SEWAGE_PRICE_PER_M3 = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    MONTHLY_FEE = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    VAT_RATE = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 5, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TARIFFS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "METERS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    CUSTOMER_ID = table.Column<int>(type: "INTEGER", nullable: false),
                    SERIAL_NUMBER = table.Column<string>(type: "VARCHAR(50)", maxLength: 50, nullable: false),
                    SERVICE_ADDRESS = table.Column<string>(type: "VARCHAR(300)", maxLength: 300, nullable: false),
                    INSTALLED_ON = table.Column<DateOnly>(type: "DATE", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_METERS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_METERS_CUSTOMERS_CUSTOMER_ID",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "CUSTOMERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "INVOICES",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    NUMBER = table.Column<string>(type: "VARCHAR(30)", maxLength: 30, nullable: false),
                    CUSTOMER_ID = table.Column<int>(type: "INTEGER", nullable: false),
                    METER_ID = table.Column<int>(type: "INTEGER", nullable: false),
                    PERIOD_FROM = table.Column<DateOnly>(type: "DATE", nullable: false),
                    PERIOD_TO = table.Column<DateOnly>(type: "DATE", nullable: false),
                    ISSUE_DATE = table.Column<DateOnly>(type: "DATE", nullable: false),
                    STATUS = table.Column<int>(type: "INTEGER", nullable: false),
                    NET = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    VAT = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    GROSS = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INVOICES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INVOICES_CUSTOMERS_CUSTOMER",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "CUSTOMERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_INVOICES_METERS_METER_ID",
                        column: x => x.METER_ID,
                        principalTable: "METERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "METER_READINGS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    METER_ID = table.Column<int>(type: "INTEGER", nullable: false),
                    READING_DATE = table.Column<DateOnly>(type: "DATE", nullable: false),
                    READING_M3 = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_METER_READINGS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_METER_READINGS_METERS_METER",
                        column: x => x.METER_ID,
                        principalTable: "METERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "INVOICE_LINES",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Fb:ValueGenerationStrategy", FbValueGenerationStrategy.IdentityColumn),
                    INVOICE_ID = table.Column<int>(type: "INTEGER", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "VARCHAR(200)", maxLength: 200, nullable: false),
                    QUANTITY = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 3, nullable: false),
                    UNIT = table.Column<string>(type: "VARCHAR(10)", maxLength: 10, nullable: false),
                    UNIT_NET_PRICE = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    VAT_RATE = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 5, scale: 4, nullable: false),
                    NET = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    VAT = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    GROSS = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INVOICE_LINES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_INVOICE_LINES_INVOICES_INVO",
                        column: x => x.INVOICE_ID,
                        principalTable: "INVOICES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_INVOICE_LINES_INVOICE_ID",
                table: "INVOICE_LINES",
                column: "INVOICE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICES_CUSTOMER_ID",
                table: "INVOICES",
                column: "CUSTOMER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICES_METER_ID",
                table: "INVOICES",
                column: "METER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_INVOICES_NUMBER",
                table: "INVOICES",
                column: "NUMBER",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_METER_READINGS_METER_ID",
                table: "METER_READINGS",
                column: "METER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_METERS_CUSTOMER_ID",
                table: "METERS",
                column: "CUSTOMER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_METERS_SERIAL_NUMBER",
                table: "METERS",
                column: "SERIAL_NUMBER",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "INVOICE_LINES");

            migrationBuilder.DropTable(
                name: "METER_READINGS");

            migrationBuilder.DropTable(
                name: "TARIFFS");

            migrationBuilder.DropTable(
                name: "INVOICES");

            migrationBuilder.DropTable(
                name: "METERS");

            migrationBuilder.DropTable(
                name: "CUSTOMERS");
        }
    }
}
