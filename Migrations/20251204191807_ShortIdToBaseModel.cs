using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ShortIdToBaseModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "TaxClassification",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "Subgroup",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "State",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "Section",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "ProductSupplier",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "ProductPrice",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "NCMCest",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "NCM",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "Group",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "EAN",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "CST",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "City",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "Cest",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShortId",
                table: "Brand",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "TaxClassification");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Subgroup");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "State");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "ProductSupplier");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "ProductPrice");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "NCMCest");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "NCM");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Group");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "EAN");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "CST");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "City");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Cest");

            migrationBuilder.DropColumn(
                name: "ShortId",
                table: "Brand");
        }
    }
}
