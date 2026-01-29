using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ProductPUGuidField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product");

            migrationBuilder.AlterColumn<Guid>(
                name: "SaleUnitId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PurchaseUnitId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product",
                column: "PurchaseUnitId",
                principalTable: "ProductUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product",
                column: "SaleUnitId",
                principalTable: "ProductUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.AlterColumn<Guid>(
                name: "SaleUnitId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "PurchaseUnitId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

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
    }
}
