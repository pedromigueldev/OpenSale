using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class NcmCestJoin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cestncm");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "ncm_cest");

            migrationBuilder.DropColumn(
                name: "id",
                table: "ncm_cest");

            migrationBuilder.DropColumn(
                name: "status",
                table: "ncm_cest");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "ncm_cest");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "ncm_cest",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "ncm_cest",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "ncm_cest",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "ncm_cest",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "cestncm",
                columns: table => new
                {
                    cests_codigo = table.Column<string>(type: "char(7)", nullable: false),
                    nc_ms_codigo = table.Column<string>(type: "char(8)", nullable: false),
                    nc_ms_excecao = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cestncm", x => new { x.cests_codigo, x.nc_ms_codigo, x.nc_ms_excecao });
                    table.ForeignKey(
                        name: "fk_cestncm_cest_cests_codigo",
                        column: x => x.cests_codigo,
                        principalTable: "cest",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cestncm_ncm_nc_ms_codigo_nc_ms_excecao",
                        columns: x => new { x.nc_ms_codigo, x.nc_ms_excecao },
                        principalTable: "ncm",
                        principalColumns: new[] { "codigo", "excecao" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cestncm_nc_ms_codigo_nc_ms_excecao",
                table: "cestncm",
                columns: new[] { "nc_ms_codigo", "nc_ms_excecao" });
        }
    }
}
