using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class StockRenewed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"""
                DELETE FROM "StockFlows" 
                WHERE "StockLocationId" NOT IN (SELECT "Id" FROM "StockLocation");
            """);

            migrationBuilder.DropForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropColumn(
                name: "StockId",
                table: "StockFlows");

            migrationBuilder.RenameColumn(
                name: "Observation",
                table: "StockFlows",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Direction",
                table: "StockFlows",
                newName: "FlowKind");

            migrationBuilder.AlterColumn<Guid>(
                name: "StockLocationId",
                table: "StockFlows",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "StockFlows",
                type: "numeric(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FlowDate",
                table: "StockFlows",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Doc",
                table: "StockFlows",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Stock",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    StockLocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentQuantity = table.Column<decimal>(type: "numeric", nullable: false),
                    MinStock = table.Column<decimal>(type: "numeric", nullable: false),
                    MaxStock = table.Column<decimal>(type: "numeric", nullable: false),
                    LastFlowDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stock", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stock_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stock_StockLocation_StockLocationId",
                        column: x => x.StockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stock_ProductId",
                table: "Stock",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Stock_Status_CreatedAt",
                table: "Stock",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Stock_StockLocationId",
                table: "Stock",
                column: "StockLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows",
                column: "StockLocationId",
                principalTable: "StockLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows");

            migrationBuilder.DropTable(
                name: "Stock");

            migrationBuilder.DropColumn(
                name: "Doc",
                table: "StockFlows");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "StockFlows",
                newName: "Observation");

            migrationBuilder.RenameColumn(
                name: "FlowKind",
                table: "StockFlows",
                newName: "Direction");

            migrationBuilder.AlterColumn<Guid>(
                name: "StockLocationId",
                table: "StockFlows",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "StockFlows",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,4)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FlowDate",
                table: "StockFlows",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<Guid>(
                name: "StockId",
                table: "StockFlows",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_StockFlows_StockLocation_StockLocationId",
                table: "StockFlows",
                column: "StockLocationId",
                principalTable: "StockLocation",
                principalColumn: "Id");
        }
    }
}
