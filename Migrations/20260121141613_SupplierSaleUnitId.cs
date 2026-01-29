using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class SupplierSaleUnitId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SupplierSaleUnit",
                table: "ProductSupplier");

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierSaleUnitId",
                table: "ProductSupplier",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_SupplierSaleUnitId",
                table: "ProductSupplier",
                column: "SupplierSaleUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductSupplier_ProductUnit_SupplierSaleUnitId",
                table: "ProductSupplier",
                column: "SupplierSaleUnitId",
                principalTable: "ProductUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductSupplier_ProductUnit_SupplierSaleUnitId",
                table: "ProductSupplier");

            migrationBuilder.DropIndex(
                name: "IX_ProductSupplier_SupplierSaleUnitId",
                table: "ProductSupplier");

            migrationBuilder.DropColumn(
                name: "SupplierSaleUnitId",
                table: "ProductSupplier");

            migrationBuilder.AddColumn<string>(
                name: "SupplierSaleUnit",
                table: "ProductSupplier",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
