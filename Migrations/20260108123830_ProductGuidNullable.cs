using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ProductGuidNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Brand_BrandId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_CST_CSTId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Group_GroupId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_NCM_NCMId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Section_SectionId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Subgroup_SubgroupId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_TaxClassification_TaxClassificationId",
                table: "Product");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxClassificationId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "SubgroupId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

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

            migrationBuilder.AlterColumn<Guid>(
                name: "NCMId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "GroupId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CestId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CSTId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "BrandId",
                table: "Product",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Brand_BrandId",
                table: "Product",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product",
                column: "CestId",
                principalTable: "CEST",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_CST_CSTId",
                table: "Product",
                column: "CSTId",
                principalTable: "CST",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Group_GroupId",
                table: "Product",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_NCM_NCMId",
                table: "Product",
                column: "NCMId",
                principalTable: "NCM",
                principalColumn: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Section_SectionId",
                table: "Product",
                column: "SectionId",
                principalTable: "Section",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Subgroup_SubgroupId",
                table: "Product",
                column: "SubgroupId",
                principalTable: "Subgroup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_TaxClassification_TaxClassificationId",
                table: "Product",
                column: "TaxClassificationId",
                principalTable: "TaxClassification",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Brand_BrandId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_CST_CSTId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Group_GroupId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_NCM_NCMId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_PurchaseUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductUnit_SaleUnitId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Section_SectionId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Subgroup_SubgroupId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_TaxClassification_TaxClassificationId",
                table: "Product");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxClassificationId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SubgroupId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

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

            migrationBuilder.AlterColumn<Guid>(
                name: "NCMId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "GroupId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CestId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CSTId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "BrandId",
                table: "Product",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Brand_BrandId",
                table: "Product",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product",
                column: "CestId",
                principalTable: "CEST",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_CST_CSTId",
                table: "Product",
                column: "CSTId",
                principalTable: "CST",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Group_GroupId",
                table: "Product",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_NCM_NCMId",
                table: "Product",
                column: "NCMId",
                principalTable: "NCM",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Section_SectionId",
                table: "Product",
                column: "SectionId",
                principalTable: "Section",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Subgroup_SubgroupId",
                table: "Product",
                column: "SubgroupId",
                principalTable: "Subgroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_TaxClassification_TaxClassificationId",
                table: "Product",
                column: "TaxClassificationId",
                principalTable: "TaxClassification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
