using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.ERP.Migrations;

/// <inheritdoc />
public partial class _20261204205906_StatesAndCities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "States",
            columns: table => new
            {
                FederalUnityCode = table.Column<int>(type: "integer", nullable: false),
                UnityName = table.Column<string>(type: "text", nullable: false),
                UnityShortName = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_States", x => x.FederalUnityCode);
            });

        migrationBuilder.CreateTable(
            name: "Cities",
            columns: table => new
            {
                CityCode = table.Column<int>(type: "integer", nullable: false),
                FederalUnityCode = table.Column<int>(type: "integer", nullable: false),
                UnityName = table.Column<string>(type: "text", nullable: false),
                CityName = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cities", x => x.CityCode);
                table.ForeignKey(
                    name: "FK_Cities_States_FederalUnityCode",
                    column: x => x.FederalUnityCode,
                    principalTable: "States",
                    principalColumn: "FederalUnityCode",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cities_FederalUnityCode",
            table: "Cities",
            column: "FederalUnityCode");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Cities");

        migrationBuilder.DropTable(
            name: "States");
    }
}
