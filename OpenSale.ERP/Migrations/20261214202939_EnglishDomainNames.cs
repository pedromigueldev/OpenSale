using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.ERP.Migrations;

/// <inheritdoc />
public partial class _20261214202939_EnglishDomainNames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities");

        migrationBuilder.RenameTable(
            name: "TableAs",
            newName: "IcmsOrigins");

        migrationBuilder.RenameTable(
            name: "TableBs",
            newName: "IcmsCsts");

        migrationBuilder.RenameColumn(
            name: "TableBId",
            table: "IcmsCsts",
            newName: "IcmsCstId");

        migrationBuilder.RenameColumn(
            name: "UnityName",
            table: "States",
            newName: "Name");

        migrationBuilder.RenameColumn(
            name: "UnityShortName",
            table: "States",
            newName: "Abbreviation");

        migrationBuilder.RenameColumn(
            name: "FederalUnityCode",
            table: "States",
            newName: "StateCode");

        migrationBuilder.RenameColumn(
            name: "UnityName",
            table: "Cities",
            newName: "StateName");

        migrationBuilder.RenameColumn(
            name: "FederalUnityCode",
            table: "Cities",
            newName: "StateCode");

        migrationBuilder.RenameIndex(
            name: "IX_Cities_FederalUnityCode",
            table: "Cities",
            newName: "IX_Cities_StateCode");

        migrationBuilder.AddForeignKey(
            name: "FK_Cities_States_StateCode",
            table: "Cities",
            column: "StateCode",
            principalTable: "States",
            principalColumn: "StateCode",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Cities_States_StateCode",
            table: "Cities");

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "States",
            newName: "UnityName");

        migrationBuilder.RenameColumn(
            name: "Abbreviation",
            table: "States",
            newName: "UnityShortName");

        migrationBuilder.RenameColumn(
            name: "StateCode",
            table: "States",
            newName: "FederalUnityCode");

        migrationBuilder.RenameColumn(
            name: "StateName",
            table: "Cities",
            newName: "UnityName");

        migrationBuilder.RenameColumn(
            name: "StateCode",
            table: "Cities",
            newName: "FederalUnityCode");

        migrationBuilder.RenameIndex(
            name: "IX_Cities_StateCode",
            table: "Cities",
            newName: "IX_Cities_FederalUnityCode");

        migrationBuilder.RenameColumn(
            name: "IcmsCstId",
            table: "IcmsCsts",
            newName: "TableBId");

        migrationBuilder.RenameTable(
            name: "IcmsCsts",
            newName: "TableBs");

        migrationBuilder.RenameTable(
            name: "IcmsOrigins",
            newName: "TableAs");

        migrationBuilder.AddForeignKey(
            name: "FK_Cities_States_FederalUnityCode",
            table: "Cities",
            column: "FederalUnityCode",
            principalTable: "States",
            principalColumn: "FederalUnityCode",
            onDelete: ReferentialAction.Cascade);
    }
}
