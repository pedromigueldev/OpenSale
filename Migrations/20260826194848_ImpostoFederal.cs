using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ImpostoFederal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "imposto_federal_id",
                table: "product",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "imposto_federal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    cst_pis_saida = table.Column<string>(type: "char(2)", nullable: false),
                    cst_pis_entrada = table.Column<string>(type: "char(2)", nullable: false),
                    aliq_pis_saida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    aliq_pis_entrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    cst_cofins_saida = table.Column<string>(type: "char(2)", nullable: false),
                    cst_cofins_entrada = table.Column<string>(type: "char(2)", nullable: false),
                    aliq_cofins_saida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    aliq_cofins_entrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_imposto_federal", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_product_imposto_federal_id",
                table: "product",
                column: "imposto_federal_id");

            migrationBuilder.CreateIndex(
                name: "ix_imposto_federal_status_created_at",
                table: "imposto_federal",
                columns: new[] { "status", "created_at" });

            migrationBuilder.AddForeignKey(
                name: "fk_product_imposto_federal_imposto_federal_id",
                table: "product",
                column: "imposto_federal_id",
                principalTable: "imposto_federal",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_imposto_federal_imposto_federal_id",
                table: "product");

            migrationBuilder.DropTable(
                name: "imposto_federal");

            migrationBuilder.DropIndex(
                name: "ix_product_imposto_federal_id",
                table: "product");

            migrationBuilder.DropColumn(
                name: "imposto_federal_id",
                table: "product");
        }
    }
}
