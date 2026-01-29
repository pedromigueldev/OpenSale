using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ProductUnitClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PurchaseUnit",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "SaleUnit",
                table: "Product");

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseUnitId",
                table: "Product",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SaleUnitId",
                table: "Product",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductUnit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_PurchaseUnitId",
                table: "Product",
                column: "PurchaseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_SaleUnitId",
                table: "Product",
                column: "SaleUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_Status_CreatedAt",
                table: "ProductUnit",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product",
                column: "PurchaseUnitId",
                principalTable: "ProductUnit",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product",
                column: "SaleUnitId",
                principalTable: "ProductUnit",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product");

            migrationBuilder.DropTable(
                name: "ProductUnit");

            migrationBuilder.DropIndex(
                name: "IX_Product_PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_SaleUnitId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "SaleUnitId",
                table: "Product");

            migrationBuilder.AddColumn<string>(
                name: "PurchaseUnit",
                table: "Product",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SaleUnit",
                table: "Product",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
