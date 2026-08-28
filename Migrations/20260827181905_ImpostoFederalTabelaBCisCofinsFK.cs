using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ImpostoFederalTabelaBCisCofinsFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_tabela_b_pis_cofins",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropIndex(
                name: "ix_tabela_b_pis_cofins_status_created_at",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "id",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "short_id",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "status",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropColumn(
                name: "cst_cofins_entrada",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_cofins_saida",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_pis_entrada",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_pis_saida",
                table: "imposto_federal");

            migrationBuilder.AddColumn<string>(
                name: "cst_cofins_entrada_id",
                table: "imposto_federal",
                type: "varchar(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_cofins_saida_id",
                table: "imposto_federal",
                type: "varchar(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_pis_entrada_id",
                table: "imposto_federal",
                type: "varchar(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_pis_saida_id",
                table: "imposto_federal",
                type: "varchar(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "pk_tabela_b_pis_cofins",
                table: "tabela_b_pis_cofins",
                column: "codigo");

            migrationBuilder.CreateIndex(
                name: "ix_imposto_federal_cst_cofins_entrada_id",
                table: "imposto_federal",
                column: "cst_cofins_entrada_id");

            migrationBuilder.CreateIndex(
                name: "ix_imposto_federal_cst_cofins_saida_id",
                table: "imposto_federal",
                column: "cst_cofins_saida_id");

            migrationBuilder.CreateIndex(
                name: "ix_imposto_federal_cst_pis_entrada_id",
                table: "imposto_federal",
                column: "cst_pis_entrada_id");

            migrationBuilder.CreateIndex(
                name: "ix_imposto_federal_cst_pis_saida_id",
                table: "imposto_federal",
                column: "cst_pis_saida_id");

            migrationBuilder.AddForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_cofins_entrada_id",
                table: "imposto_federal",
                column: "cst_cofins_entrada_id",
                principalTable: "tabela_b_pis_cofins",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_cofins_saida_id",
                table: "imposto_federal",
                column: "cst_cofins_saida_id",
                principalTable: "tabela_b_pis_cofins",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_pis_entrada_id",
                table: "imposto_federal",
                column: "cst_pis_entrada_id",
                principalTable: "tabela_b_pis_cofins",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_pis_saida_id",
                table: "imposto_federal",
                column: "cst_pis_saida_id",
                principalTable: "tabela_b_pis_cofins",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_cofins_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_cofins_saida_id",
                table: "imposto_federal");

            migrationBuilder.DropForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_pis_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropForeignKey(
                name: "fk_imposto_federal_tabela_b_pis_cofins_cst_pis_saida_id",
                table: "imposto_federal");

            migrationBuilder.DropPrimaryKey(
                name: "pk_tabela_b_pis_cofins",
                table: "tabela_b_pis_cofins");

            migrationBuilder.DropIndex(
                name: "ix_imposto_federal_cst_cofins_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropIndex(
                name: "ix_imposto_federal_cst_cofins_saida_id",
                table: "imposto_federal");

            migrationBuilder.DropIndex(
                name: "ix_imposto_federal_cst_pis_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropIndex(
                name: "ix_imposto_federal_cst_pis_saida_id",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_cofins_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_cofins_saida_id",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_pis_entrada_id",
                table: "imposto_federal");

            migrationBuilder.DropColumn(
                name: "cst_pis_saida_id",
                table: "imposto_federal");

            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "tabela_b_pis_cofins",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "tabela_b_pis_cofins",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "short_id",
                table: "tabela_b_pis_cofins",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "tabela_b_pis_cofins",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "tabela_b_pis_cofins",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "cst_cofins_entrada",
                table: "imposto_federal",
                type: "char(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_cofins_saida",
                table: "imposto_federal",
                type: "char(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_pis_entrada",
                table: "imposto_federal",
                type: "char(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cst_pis_saida",
                table: "imposto_federal",
                type: "char(2)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "pk_tabela_b_pis_cofins",
                table: "tabela_b_pis_cofins",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "ix_tabela_b_pis_cofins_status_created_at",
                table: "tabela_b_pis_cofins",
                columns: new[] { "status", "created_at" });
        }
    }
}
