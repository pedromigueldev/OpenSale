using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class StockComposedPK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockFlows_Product_ProductId",
                table: "StockFlows");

            migrationBuilder.DropForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropIndex(
                name: "IX_StockFlows_ProductId",
                table: "StockFlows");

            migrationBuilder.DropIndex(
                name: "IX_StockFlows_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stock",
                table: "Stock");

            migrationBuilder.DropIndex(
                name: "IX_Stock_ProductId",
                table: "Stock");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "StockFlows");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Stock");

            migrationBuilder.AlterColumn<Guid>(
                name: "StockLocationId",
                table: "StockFlows",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "StockProductId",
                table: "StockFlows",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Stock",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stock",
                table: "Stock",
                columns: new[] { "ProductId", "StockLocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_StockProductId_StockLocationId",
                table: "StockFlows",
                columns: new[] { "StockProductId", "StockLocationId" });

            migrationBuilder.AddForeignKey(
                name: "FK_StockFlows_Stock_StockProductId_StockLocationId",
                table: "StockFlows",
                columns: new[] { "StockProductId", "StockLocationId" },
                principalTable: "Stock",
                principalColumns: new[] { "ProductId", "StockLocationId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockFlows_Stock_StockProductId_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropIndex(
                name: "IX_StockFlows_StockProductId_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stock",
                table: "Stock");

            migrationBuilder.DropColumn(
                name: "StockProductId",
                table: "StockFlows");

            migrationBuilder.AlterColumn<Guid>(
                name: "StockLocationId",
                table: "StockFlows",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "StockFlows",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Stock",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "Stock",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stock",
                table: "Stock",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_ProductId",
                table: "StockFlows",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_StockLocationId",
                table: "StockFlows",
                column: "StockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Stock_ProductId",
                table: "Stock",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockFlows_Product_ProductId",
                table: "StockFlows",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows",
                column: "StockLocationId",
                principalTable: "StockLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
