using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class CSTTablesRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "TableB",
                type: "varchar(2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "TableA",
                type: "varchar(1)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<Guid>(
                name: "TableAId",
                table: "CST",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TableBId",
                table: "CST",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CST_TableAId",
                table: "CST",
                column: "TableAId");

            migrationBuilder.CreateIndex(
                name: "IX_CST_TableBId",
                table: "CST",
                column: "TableBId");

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableA_TableAId",
                table: "CST",
                column: "TableAId",
                principalTable: "TableA",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableB_TableBId",
                table: "CST",
                column: "TableBId",
                principalTable: "TableB",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableA_TableAId",
                table: "CST");

            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableB_TableBId",
                table: "CST");

            migrationBuilder.DropIndex(
                name: "IX_CST_TableAId",
                table: "CST");

            migrationBuilder.DropIndex(
                name: "IX_CST_TableBId",
                table: "CST");

            migrationBuilder.DropColumn(
                name: "TableAId",
                table: "CST");

            migrationBuilder.DropColumn(
                name: "TableBId",
                table: "CST");

            migrationBuilder.AlterColumn<int>(
                name: "Code",
                table: "TableB",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(2)");

            migrationBuilder.AlterColumn<int>(
                name: "Code",
                table: "TableA",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(1)");
        }
    }
}
