using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class StockRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockRequest",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    OriginStockLocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    DestinationStockLocationId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequest_StockLocation_DestinationStockLocationId",
                        column: x => x.DestinationStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequest_StockLocation_OriginStockLocationId",
                        column: x => x.OriginStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StockRequestItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    StockRequestId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequestItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequestItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockRequestItem_StockRequest_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_DestinationStockLocationId",
                table: "StockRequest",
                column: "DestinationStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_OriginStockLocationId",
                table: "StockRequest",
                column: "OriginStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_Status_CreatedAt",
                table: "StockRequest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_ProductId",
                table: "StockRequestItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_Status_CreatedAt",
                table: "StockRequestItem",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_StockRequestId",
                table: "StockRequestItem",
                column: "StockRequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockRequestItem");

            migrationBuilder.DropTable(
                name: "StockRequest");
        }
    }
}
