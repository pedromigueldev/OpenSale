using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class NcmCestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ncm_cest",
                columns: table => new
                {
                    cest_codigo = table.Column<int>(type: "char(7)", nullable: false),
                    ncm_codigo = table.Column<string>(type: "char(8)", nullable: false),
                    ncm_excecao = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ncm_cest", x => new { x.cest_codigo, x.ncm_codigo, x.ncm_excecao });
                    table.ForeignKey(
                        name: "fk_ncm_cest_cest_cest_codigo",
                        column: x => x.cest_codigo,
                        principalTable: "cest",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ncm_cest_ncm_ncm_codigo_ncm_excecao",
                        columns: x => new { x.ncm_codigo, x.ncm_excecao },
                        principalTable: "ncm",
                        principalColumns: new[] { "codigo", "excecao" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ncm_cest_ncm_codigo_ncm_excecao",
                table: "ncm_cest",
                columns: new[] { "ncm_codigo", "ncm_excecao" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ncm_cest");
        }
    }
}
