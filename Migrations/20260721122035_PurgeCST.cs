using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class PurgeCST : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaxClassification_CST_CSTId",
                table: "TaxClassification");

            migrationBuilder.RenameColumn(
                name: "CSTId",
                table: "TaxClassification",
                newName: "TableBId");

            migrationBuilder.RenameIndex(
                name: "IX_TaxClassification_CSTId",
                table: "TaxClassification",
                newName: "IX_TaxClassification_TableBId");

            migrationBuilder.AddColumn<Guid>(
                name: "TableAId",
                table: "TaxClassification",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_TableAId",
                table: "TaxClassification",
                column: "TableAId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaxClassification_TableA_TableAId",
                table: "TaxClassification",
                column: "TableAId",
                principalTable: "TableA",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaxClassification_TableB_TableBId",
                table: "TaxClassification",
                column: "TableBId",
                principalTable: "TableB",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaxClassification_TableA_TableAId",
                table: "TaxClassification");

            migrationBuilder.DropForeignKey(
                name: "FK_TaxClassification_TableB_TableBId",
                table: "TaxClassification");

            migrationBuilder.DropIndex(
                name: "IX_TaxClassification_TableAId",
                table: "TaxClassification");

            migrationBuilder.DropColumn(
                name: "TableAId",
                table: "TaxClassification");

            migrationBuilder.RenameColumn(
                name: "TableBId",
                table: "TaxClassification",
                newName: "CSTId");

            migrationBuilder.RenameIndex(
                name: "IX_TaxClassification_TableBId",
                table: "TaxClassification",
                newName: "IX_TaxClassification_CSTId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaxClassification_CST_CSTId",
                table: "TaxClassification",
                column: "CSTId",
                principalTable: "CST",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
