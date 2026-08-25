using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class Tributacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "tributacao_id",
                table: "product",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tributacao",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    tabela_a_saida_id = table.Column<string>(type: "text", nullable: false),
                    tabela_a_entrada_id = table.Column<string>(type: "text", nullable: false),
                    tabela_b_saida_id = table.Column<string>(type: "text", nullable: false),
                    tabela_b_entrada_id = table.Column<string>(type: "text", nullable: false),
                    tabela_a_saida_id1 = table.Column<int>(type: "integer", nullable: true),
                    tabela_a_entrada_id1 = table.Column<int>(type: "integer", nullable: true),
                    tabela_b_saida_id1 = table.Column<int>(type: "integer", nullable: true),
                    tabela_b_entrada_id1 = table.Column<int>(type: "integer", nullable: true),
                    aliquota_saida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    aliquota_entrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    cfop_saida = table.Column<string>(type: "char(4)", nullable: false),
                    cfop_entrada = table.Column<string>(type: "char(4)", nullable: false),
                    csosn_saida = table.Column<string>(type: "varchar(4)", nullable: false),
                    csosn_entrada = table.Column<string>(type: "varchar(4)", nullable: false),
                    aliquota_reducao_saida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    aliquota_reducao_entrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    short_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tributacao", x => x.id);
                    table.ForeignKey(
                        name: "fk_tributacao_table_a_tabela_a_entrada_id1",
                        column: x => x.tabela_a_entrada_id1,
                        principalTable: "table_a",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_tributacao_table_a_tabela_a_saida_id1",
                        column: x => x.tabela_a_saida_id1,
                        principalTable: "table_a",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_tributacao_table_b_tabela_b_entrada_id1",
                        column: x => x.tabela_b_entrada_id1,
                        principalTable: "table_b",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_tributacao_table_b_tabela_b_saida_id1",
                        column: x => x.tabela_b_saida_id1,
                        principalTable: "table_b",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_product_tributacao_id",
                table: "product",
                column: "tributacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_status_created_at",
                table: "tributacao",
                columns: new[] { "status", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_tabela_a_entrada_id1",
                table: "tributacao",
                column: "tabela_a_entrada_id1");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_tabela_a_saida_id1",
                table: "tributacao",
                column: "tabela_a_saida_id1");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_tabela_b_entrada_id1",
                table: "tributacao",
                column: "tabela_b_entrada_id1");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_tabela_b_saida_id1",
                table: "tributacao",
                column: "tabela_b_saida_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_product_tributacao_tributacao_id",
                table: "product",
                column: "tributacao_id",
                principalTable: "tributacao",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_tributacao_tributacao_id",
                table: "product");

            migrationBuilder.DropTable(
                name: "tributacao");

            migrationBuilder.DropIndex(
                name: "ix_product_tributacao_id",
                table: "product");

            migrationBuilder.DropColumn(
                name: "tributacao_id",
                table: "product");
        }
    }
}
