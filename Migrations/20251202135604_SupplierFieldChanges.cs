using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class SupplierFieldChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TaxClassification_CreatedAt",
                table: "TaxClassification");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_CreatedAt",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_Subgroup_CreatedAt",
                table: "Subgroup");

            migrationBuilder.DropIndex(
                name: "IX_Store_CreatedAt",
                table: "Store");

            migrationBuilder.DropIndex(
                name: "IX_State_CreatedAt",
                table: "State");

            migrationBuilder.DropIndex(
                name: "IX_Section_CreatedAt",
                table: "Section");

            migrationBuilder.DropIndex(
                name: "IX_ProductSupplier_CreatedAt",
                table: "ProductSupplier");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrice_CreatedAt",
                table: "ProductPrice");

            migrationBuilder.DropIndex(
                name: "IX_Product_CreatedAt",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_NCMCest_CreatedAt",
                table: "NCMCest");

            migrationBuilder.DropIndex(
                name: "IX_NCM_CreatedAt",
                table: "NCM");

            migrationBuilder.DropIndex(
                name: "IX_Group_CreatedAt",
                table: "Group");

            migrationBuilder.DropIndex(
                name: "IX_EAN_CreatedAt",
                table: "EAN");

            migrationBuilder.DropIndex(
                name: "IX_CST_CreatedAt",
                table: "CST");

            migrationBuilder.DropIndex(
                name: "IX_Client_CreatedAt",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_City_CreatedAt",
                table: "City");

            migrationBuilder.DropIndex(
                name: "IX_Cest_CreatedAt",
                table: "Cest");

            migrationBuilder.DropIndex(
                name: "IX_Brand_CreatedAt",
                table: "Brand");

            migrationBuilder.RenameColumn(
                name: "ShortId",
                table: "CST",
                newName: "CSTCode");

            migrationBuilder.AddColumn<bool>(
                name: "IsTransportCompany",
                table: "Supplier",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Group",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "StateId",
                table: "City",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_Status_CreatedAt",
                table: "TaxClassification",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_Status_CreatedAt",
                table: "Supplier",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Subgroup_Status_CreatedAt",
                table: "Subgroup",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Store_Status_CreatedAt",
                table: "Store",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_State_Status_CreatedAt",
                table: "State",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Section_Status_CreatedAt",
                table: "Section",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_Status_CreatedAt",
                table: "ProductSupplier",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_Status_CreatedAt",
                table: "ProductPrice",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Product_Status_CreatedAt",
                table: "Product",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NCMCest_Status_CreatedAt",
                table: "NCMCest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NCM_Status_CreatedAt",
                table: "NCM",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Group_Status_CreatedAt",
                table: "Group",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EAN_Status_CreatedAt",
                table: "EAN",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CST_Status_CreatedAt",
                table: "CST",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Client_Status_CreatedAt",
                table: "Client",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_City_StateId",
                table: "City",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_City_Status_CreatedAt",
                table: "City",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Cest_Status_CreatedAt",
                table: "Cest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Brand_Status_CreatedAt",
                table: "Brand",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_City_State_StateId",
                table: "City",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_City_State_StateId",
                table: "City");

            migrationBuilder.DropIndex(
                name: "IX_TaxClassification_Status_CreatedAt",
                table: "TaxClassification");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_Status_CreatedAt",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_Subgroup_Status_CreatedAt",
                table: "Subgroup");

            migrationBuilder.DropIndex(
                name: "IX_Store_Status_CreatedAt",
                table: "Store");

            migrationBuilder.DropIndex(
                name: "IX_State_Status_CreatedAt",
                table: "State");

            migrationBuilder.DropIndex(
                name: "IX_Section_Status_CreatedAt",
                table: "Section");

            migrationBuilder.DropIndex(
                name: "IX_ProductSupplier_Status_CreatedAt",
                table: "ProductSupplier");

            migrationBuilder.DropIndex(
                name: "IX_ProductPrice_Status_CreatedAt",
                table: "ProductPrice");

            migrationBuilder.DropIndex(
                name: "IX_Product_Status_CreatedAt",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_NCMCest_Status_CreatedAt",
                table: "NCMCest");

            migrationBuilder.DropIndex(
                name: "IX_NCM_Status_CreatedAt",
                table: "NCM");

            migrationBuilder.DropIndex(
                name: "IX_Group_Status_CreatedAt",
                table: "Group");

            migrationBuilder.DropIndex(
                name: "IX_EAN_Status_CreatedAt",
                table: "EAN");

            migrationBuilder.DropIndex(
                name: "IX_CST_Status_CreatedAt",
                table: "CST");

            migrationBuilder.DropIndex(
                name: "IX_Client_Status_CreatedAt",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_City_StateId",
                table: "City");

            migrationBuilder.DropIndex(
                name: "IX_City_Status_CreatedAt",
                table: "City");

            migrationBuilder.DropIndex(
                name: "IX_Cest_Status_CreatedAt",
                table: "Cest");

            migrationBuilder.DropIndex(
                name: "IX_Brand_Status_CreatedAt",
                table: "Brand");

            migrationBuilder.DropColumn(
                name: "IsTransportCompany",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Group");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "City");

            migrationBuilder.RenameColumn(
                name: "CSTCode",
                table: "CST",
                newName: "ShortId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_CreatedAt",
                table: "TaxClassification",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CreatedAt",
                table: "Supplier",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Subgroup_CreatedAt",
                table: "Subgroup",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Store_CreatedAt",
                table: "Store",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_State_CreatedAt",
                table: "State",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Section_CreatedAt",
                table: "Section",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_CreatedAt",
                table: "ProductSupplier",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_CreatedAt",
                table: "ProductPrice",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CreatedAt",
                table: "Product",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_NCMCest_CreatedAt",
                table: "NCMCest",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_NCM_CreatedAt",
                table: "NCM",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Group_CreatedAt",
                table: "Group",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_EAN_CreatedAt",
                table: "EAN",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CST_CreatedAt",
                table: "CST",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Client_CreatedAt",
                table: "Client",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_City_CreatedAt",
                table: "City",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Cest_CreatedAt",
                table: "Cest",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Brand_CreatedAt",
                table: "Brand",
                column: "CreatedAt");
        }
    }
}
