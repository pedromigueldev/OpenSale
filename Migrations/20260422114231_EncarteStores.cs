using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class EncarteStores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encarte_Store_StoreId",
                table: "Encarte");

            migrationBuilder.DropIndex(
                name: "IX_Encarte_StoreId",
                table: "Encarte");

            migrationBuilder.AddColumn<Guid>(
                name: "EncarteId",
                table: "Store",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Store_EncarteId",
                table: "Store",
                column: "EncarteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Store_Encarte_EncarteId",
                table: "Store",
                column: "EncarteId",
                principalTable: "Encarte",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Store_Encarte_EncarteId",
                table: "Store");

            migrationBuilder.DropIndex(
                name: "IX_Store_EncarteId",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "EncarteId",
                table: "Store");

            migrationBuilder.CreateIndex(
                name: "IX_Encarte_StoreId",
                table: "Encarte",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Encarte_Store_StoreId",
                table: "Encarte",
                column: "StoreId",
                principalTable: "Store",
                principalColumn: "Id");
        }
    }
}
