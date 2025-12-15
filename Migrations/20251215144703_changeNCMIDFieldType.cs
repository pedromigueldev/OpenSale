using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class changeNCMIDFieldType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "NCMId",
                table: "NCM",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateTable(
                name: "CestNCM",
                columns: table => new
                {
                    CestsId = table.Column<Guid>(type: "uuid", nullable: false),
                    NCMsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CestNCM", x => new { x.CestsId, x.NCMsId });
                    table.ForeignKey(
                        name: "FK_CestNCM_Cest_CestsId",
                        column: x => x.CestsId,
                        principalTable: "Cest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CestNCM_NCM_NCMsId",
                        column: x => x.NCMsId,
                        principalTable: "NCM",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CestNCM_NCMsId",
                table: "CestNCM",
                column: "NCMsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CestNCM");

            migrationBuilder.AlterColumn<int>(
                name: "NCMId",
                table: "NCM",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
