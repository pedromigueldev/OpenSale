using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.ERP.Migrations;

/// <inheritdoc />
public partial class _20261210185743_Banks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Banks",
            columns: table => new
            {
                Code = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Banks", x => x.Code);
            });

        migrationBuilder.CreateTable(
            name: "CurrentAccounts",
            columns: table => new
            {
                CurrentAccountId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                StoreId = table.Column<int>(type: "integer", nullable: true),
                BankId = table.Column<int>(type: "integer", nullable: true),
                Agency = table.Column<string>(type: "text", nullable: true),
                Account = table.Column<string>(type: "text", nullable: true),
                Operation = table.Column<string>(type: "text", nullable: true),
                Name = table.Column<string>(type: "text", nullable: false),
                InitialBalance = table.Column<decimal>(type: "numeric", nullable: false),
                CurrentAccountType = table.Column<int>(type: "integer", nullable: false),
                BankCode = table.Column<string>(type: "text", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CurrentAccounts", x => x.CurrentAccountId);
                table.ForeignKey(
                    name: "FK_CurrentAccounts_Banks_BankCode",
                    column: x => x.BankCode,
                    principalTable: "Banks",
                    principalColumn: "Code");
            });

        migrationBuilder.CreateIndex(
            name: "IX_CurrentAccounts_BankCode",
            table: "CurrentAccounts",
            column: "BankCode");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CurrentAccounts");

        migrationBuilder.DropTable(
            name: "Banks");
    }
}
