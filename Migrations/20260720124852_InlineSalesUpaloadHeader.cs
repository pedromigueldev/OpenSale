using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class InlineSalesUpaloadHeader : Migration
    {

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@$"ALTER TABLE ""SaleItemUpload"" ALTER COLUMN ""PisAliquot"" TYPE numeric USING ""PisAliquot""::numeric;");
            
            migrationBuilder.Sql(
                @$"ALTER TABLE ""SaleItemUpload"" ALTER COLUMN ""CofinsAliquot"" TYPE numeric USING ""CofinsAliquot""::numeric;");
            
            migrationBuilder.AlterColumn<decimal>(
                name: "PisAliquot",
                table: "SaleItemUpload",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "CofinsAliquot",
                table: "SaleItemUpload",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_SaleHeaderUpload_StoreId_PosNumber_SaleDate_SequentialNumber",
                table: "SaleHeaderUpload",
                columns: new[] { "StoreId", "PosNumber", "SaleDate", "SequentialNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SaleHeaderUpload_StoreId_PosNumber_SaleDate_SequentialNumber",
                table: "SaleHeaderUpload");

            migrationBuilder.AlterColumn<string>(
                name: "PisAliquot",
                table: "SaleItemUpload",
                type: "text",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "CofinsAliquot",
                table: "SaleItemUpload",
                type: "text",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");
        }
    }
}
