using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class StoreCRTField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSimplesNacional",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "IsTransportCompany",
                table: "Store");

            migrationBuilder.RenameColumn(
                name: "TaxType",
                table: "Store",
                newName: "CRT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CRT",
                table: "Store",
                newName: "TaxType");

            migrationBuilder.AddColumn<bool>(
                name: "IsSimplesNacional",
                table: "Store",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTransportCompany",
                table: "Store",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
