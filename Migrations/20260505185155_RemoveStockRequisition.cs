using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStockRequisition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StockRequisition");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StockRequisition",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DestinationStockLocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OriginStockLocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Observation = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    RequisitionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequisition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequisition_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockRequisition_StockLocation_DestinationStockLocationId",
                        column: x => x.DestinationStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockRequisition_StockLocation_OriginStockLocationId",
                        column: x => x.OriginStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequisition_DestinationStockLocationId",
                table: "StockRequisition",
                column: "DestinationStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequisition_OriginStockLocationId",
                table: "StockRequisition",
                column: "OriginStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequisition_ProductId",
                table: "StockRequisition",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequisition_Status_CreatedAt",
                table: "StockRequisition",
                columns: new[] { "Status", "CreatedAt" });
        }
    }
}
