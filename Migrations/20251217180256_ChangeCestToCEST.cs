using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCestToCEST : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CestNCM_Cest_CestsId",
                table: "CestNCM");

            migrationBuilder.DropForeignKey(
                name: "FK_CestNCM_NCM_NCMsId",
                table: "CestNCM");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Cest_CestId",
                table: "Product");

            migrationBuilder.DropTable(
                name: "NCMCest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CestNCM",
                table: "CestNCM");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cest",
                table: "Cest");

            migrationBuilder.RenameTable(
                name: "CestNCM",
                newName: "CESTNCM");

            migrationBuilder.RenameTable(
                name: "Cest",
                newName: "CEST");

            migrationBuilder.RenameIndex(
                name: "IX_CestNCM_NCMsId",
                table: "CESTNCM",
                newName: "IX_CESTNCM_NCMsId");

            migrationBuilder.RenameIndex(
                name: "IX_Cest_Status_CreatedAt",
                table: "CEST",
                newName: "IX_CEST_Status_CreatedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CESTNCM",
                table: "CESTNCM",
                columns: new[] { "CestsId", "NCMsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CEST",
                table: "CEST",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CESTNCM_CEST_CestsId",
                table: "CESTNCM",
                column: "CestsId",
                principalTable: "CEST",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CESTNCM_NCM_NCMsId",
                table: "CESTNCM",
                column: "NCMsId",
                principalTable: "NCM",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product",
                column: "CestId",
                principalTable: "CEST",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CESTNCM_CEST_CestsId",
                table: "CESTNCM");

            migrationBuilder.DropForeignKey(
                name: "FK_CESTNCM_NCM_NCMsId",
                table: "CESTNCM");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_CEST_CestId",
                table: "Product");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CESTNCM",
                table: "CESTNCM");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CEST",
                table: "CEST");

            migrationBuilder.RenameTable(
                name: "CESTNCM",
                newName: "CestNCM");

            migrationBuilder.RenameTable(
                name: "CEST",
                newName: "Cest");

            migrationBuilder.RenameIndex(
                name: "IX_CESTNCM_NCMsId",
                table: "CestNCM",
                newName: "IX_CestNCM_NCMsId");

            migrationBuilder.RenameIndex(
                name: "IX_CEST_Status_CreatedAt",
                table: "Cest",
                newName: "IX_Cest_Status_CreatedAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CestNCM",
                table: "CestNCM",
                columns: new[] { "CestsId", "NCMsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cest",
                table: "Cest",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "NCMCest",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CestId = table.Column<int>(type: "integer", nullable: false),
                    NCMId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NCMCest", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NCMCest_Status_CreatedAt",
                table: "NCMCest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_CestNCM_Cest_CestsId",
                table: "CestNCM",
                column: "CestsId",
                principalTable: "Cest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CestNCM_NCM_NCMsId",
                table: "CestNCM",
                column: "NCMsId",
                principalTable: "NCM",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Cest_CestId",
                table: "Product",
                column: "CestId",
                principalTable: "Cest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
