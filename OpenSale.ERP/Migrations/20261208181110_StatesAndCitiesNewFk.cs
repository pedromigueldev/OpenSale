using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.ERP.Migrations;

/// <inheritdoc />
public partial class _20261208181110_StatesAndCitiesNewFk : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities");

        migrationBuilder.AddForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities",
            column: "FederalUnityCode",
            principalTable: "States",
            principalColumn: "FederalUnityCode",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities");

        migrationBuilder.AddForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities",
            column: "FederalUnityCode",
            principalTable: "States",
            principalColumn: "FederalUnityCode",
            onDelete: ReferentialAction.Restrict);
    }
}
