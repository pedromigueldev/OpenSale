using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class StoreToDebt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Debt"
            );
            
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Debt",
                type: "integer",
                nullable: false
            );

            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "Debt",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Debt_StoreId",
                table: "Debt",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debt_Store_StoreId",
                table: "Debt",
                column: "StoreId",
                principalTable: "Store",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debt_Store_StoreId",
                table: "Debt");

            migrationBuilder.DropIndex(
                name: "IX_Debt_StoreId",
                table: "Debt");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Debt");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Debt",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000")
            );
        }
    }
}
