using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameCompanyStatusToTaxStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "GrossTaxLiability",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NetTaxableAmount",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAfterCredits",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxDue",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxRefund",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalTaxReduction",
                table: "TaxComputation",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TaxStatus",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GrossTaxLiability",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "NetTaxableAmount",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "TaxAfterCredits",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "TaxDue",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "TaxRefund",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "TotalTaxReduction",
                table: "TaxComputation");

            migrationBuilder.DropColumn(
                name: "TaxStatus",
                table: "Companies");
        }
    }
}
