using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.ERP.Migrations;

/// <inheritdoc />
public partial class _20261226233012_Products : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                ProductId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Description = table.Column<string>(type: "TEXT", nullable: false),
                DescriptionReduced = table.Column<string>(type: "TEXT", nullable: false),
                SaleQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                PurchaseQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                HasStock = table.Column<bool>(type: "INTEGER", nullable: false),
                IsFractioned = table.Column<bool>(type: "INTEGER", nullable: false),
                HasScaleIntegration = table.Column<bool>(type: "INTEGER", nullable: false),
                HasPDVIntegration = table.Column<bool>(type: "INTEGER", nullable: false),
                MaxDiscount = table.Column<decimal>(type: "TEXT", nullable: false),
                InactivationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                MinStock = table.Column<decimal>(type: "TEXT", nullable: false),
                MaxStock = table.Column<decimal>(type: "TEXT", nullable: false),
                NetWeight = table.Column<decimal>(type: "TEXT", nullable: false),
                GrossWeight = table.Column<decimal>(type: "TEXT", nullable: false),
                Image = table.Column<byte[]>(type: "BLOB", nullable: false),
                BrandId = table.Column<int>(type: "INTEGER", nullable: false),
                SectionId = table.Column<int>(type: "INTEGER", nullable: false),
                GroupId = table.Column<int>(type: "INTEGER", nullable: false),
                SubgroupId = table.Column<int>(type: "INTEGER", nullable: false),
                CSTId = table.Column<int>(type: "INTEGER", nullable: true),
                TaxClassificationId = table.Column<int>(type: "INTEGER", nullable: false),
                PisCofinsTaxRuleId = table.Column<int>(type: "INTEGER", nullable: true),
                NCMId = table.Column<int>(type: "INTEGER", nullable: false),
                CestId = table.Column<int>(type: "INTEGER", nullable: false),
                SaleUnitId = table.Column<int>(type: "INTEGER", nullable: false),
                PurchaseUnitId = table.Column<int>(type: "INTEGER", nullable: false),
                TaxRuleId = table.Column<int>(type: "INTEGER", nullable: false),
                SimilarId = table.Column<int>(type: "INTEGER", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.ProductId);
            });

        migrationBuilder.CreateTable(
            name: "EAN",
            columns: table => new
            {
                EANId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                EANString = table.Column<string>(type: "TEXT", nullable: false),
                Factor = table.Column<decimal>(type: "TEXT", nullable: false),
                IsTaxValid = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EAN", x => x.EANId);
                table.ForeignKey(
                    name: "FK_EAN_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductPrice",
            columns: table => new
            {
                ProductPriceId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                StoreId = table.Column<int>(type: "INTEGER", nullable: false),
                ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                Cost = table.Column<decimal>(type: "TEXT", nullable: false),
                Markup = table.Column<decimal>(type: "TEXT", nullable: false),
                OfferPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                SalePrice = table.Column<decimal>(type: "TEXT", nullable: false),
                Markup2 = table.Column<decimal>(type: "TEXT", nullable: false),
                OfferPrice2 = table.Column<decimal>(type: "TEXT", nullable: false),
                SalePrice2 = table.Column<decimal>(type: "TEXT", nullable: false),
                MinQuantitySale2 = table.Column<decimal>(type: "TEXT", nullable: false),
                Markup3 = table.Column<decimal>(type: "TEXT", nullable: false),
                OfferPrice3 = table.Column<decimal>(type: "TEXT", nullable: false),
                SalePrice3 = table.Column<decimal>(type: "TEXT", nullable: false),
                MinQuantitySale3 = table.Column<decimal>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductPrice", x => x.ProductPriceId);
                table.ForeignKey(
                    name: "FK_ProductPrice_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProductSupplier",
            columns: table => new
            {
                ProductSupplierId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                SupplierSaleUnitId = table.Column<int>(type: "INTEGER", nullable: false),
                Multiplier = table.Column<decimal>(type: "TEXT", nullable: false),
                ProductSupplierRefCode = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductSupplier", x => x.ProductSupplierId);
                table.ForeignKey(
                    name: "FK_ProductSupplier_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "ProductId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EAN_ProductId",
            table: "EAN",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductPrice_ProductId",
            table: "ProductPrice",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductSupplier_ProductId",
            table: "ProductSupplier",
            column: "ProductId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EAN");

        migrationBuilder.DropTable(
            name: "ProductPrice");

        migrationBuilder.DropTable(
            name: "ProductSupplier");

        migrationBuilder.DropTable(
            name: "Products");
    }
}
