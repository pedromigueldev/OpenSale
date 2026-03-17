using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class RenameFlowDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateFlow",
                table: "StockFlows",
                newName: "FlowDate");

            migrationBuilder.RenameColumn(
                name: "DateFlow",
                table: "Stock",
                newName: "FlowDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FlowDate",
                table: "StockFlows",
                newName: "DateFlow");

            migrationBuilder.RenameColumn(
                name: "FlowDate",
                table: "Stock",
                newName: "DateFlow");
        }
    }
}
