using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class CfopTributacaoRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "cfop_saida",
                table: "tributacao",
                newName: "cfop_saida_id");

            migrationBuilder.RenameColumn(
                name: "cfop_entrada",
                table: "tributacao",
                newName: "cfop_entrada_id");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_cfop_entrada_id",
                table: "tributacao",
                column: "cfop_entrada_id");

            migrationBuilder.CreateIndex(
                name: "ix_tributacao_cfop_saida_id",
                table: "tributacao",
                column: "cfop_saida_id");

            migrationBuilder.AddForeignKey(
                name: "fk_tributacao_cfop_cfop_entrada_id",
                table: "tributacao",
                column: "cfop_entrada_id",
                principalTable: "cfop",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_tributacao_cfop_cfop_saida_id",
                table: "tributacao",
                column: "cfop_saida_id",
                principalTable: "cfop",
                principalColumn: "codigo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_tributacao_cfop_cfop_entrada_id",
                table: "tributacao");

            migrationBuilder.DropForeignKey(
                name: "fk_tributacao_cfop_cfop_saida_id",
                table: "tributacao");

            migrationBuilder.DropIndex(
                name: "ix_tributacao_cfop_entrada_id",
                table: "tributacao");

            migrationBuilder.DropIndex(
                name: "ix_tributacao_cfop_saida_id",
                table: "tributacao");

            migrationBuilder.RenameColumn(
                name: "cfop_saida_id",
                table: "tributacao",
                newName: "cfop_saida");

            migrationBuilder.RenameColumn(
                name: "cfop_entrada_id",
                table: "tributacao",
                newName: "cfop_entrada");
        }
    }
}
