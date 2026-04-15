using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class EncarteStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "Encarte",
                type: "uuid",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encarte_Store_StoreId",
                table: "Encarte");

            migrationBuilder.DropIndex(
                name: "IX_Encarte_StoreId",
                table: "Encarte");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "Encarte");
        }
    }
}
