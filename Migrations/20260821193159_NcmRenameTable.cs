using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class NcmRenameTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cestncm_ncms_nc_ms_codigo_nc_ms_excecao",
                table: "cestncm");

            migrationBuilder.DropForeignKey(
                name: "fk_product_ncms_ncm_codigo_ncm_excecao",
                table: "product");

            migrationBuilder.DropPrimaryKey(
                name: "pk_ncms",
                table: "ncms");

            migrationBuilder.RenameTable(
                name: "ncms",
                newName: "ncm");

            migrationBuilder.AlterColumn<string>(
                name: "ncm_codigo",
                table: "product",
                type: "char(8)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "nc_ms_codigo",
                table: "cestncm",
                type: "char(8)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "ncm",
                type: "char(8)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying",
                oldMaxLength: 8);

            migrationBuilder.AddPrimaryKey(
                name: "pk_ncm",
                table: "ncm",
                columns: new[] { "codigo", "excecao" });

            migrationBuilder.AddForeignKey(
                name: "fk_cestncm_ncm_nc_ms_codigo_nc_ms_excecao",
                table: "cestncm",
                columns: new[] { "nc_ms_codigo", "nc_ms_excecao" },
                principalTable: "ncm",
                principalColumns: new[] { "codigo", "excecao" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_product_ncm_ncm_codigo_ncm_excecao",
                table: "product",
                columns: new[] { "ncm_codigo", "ncm_excecao" },
                principalTable: "ncm",
                principalColumns: new[] { "codigo", "excecao" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cestncm_ncm_nc_ms_codigo_nc_ms_excecao",
                table: "cestncm");

            migrationBuilder.DropForeignKey(
                name: "fk_product_ncm_ncm_codigo_ncm_excecao",
                table: "product");

            migrationBuilder.DropPrimaryKey(
                name: "pk_ncm",
                table: "ncm");

            migrationBuilder.RenameTable(
                name: "ncm",
                newName: "ncms");

            migrationBuilder.AlterColumn<string>(
                name: "ncm_codigo",
                table: "product",
                type: "character varying",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "char(8)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "nc_ms_codigo",
                table: "cestncm",
                type: "character varying",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(8)");

            migrationBuilder.AlterColumn<string>(
                name: "codigo",
                table: "ncms",
                type: "character varying",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(8)");

            migrationBuilder.AddPrimaryKey(
                name: "pk_ncms",
                table: "ncms",
                columns: new[] { "codigo", "excecao" });

            migrationBuilder.AddForeignKey(
                name: "fk_cestncm_ncms_nc_ms_codigo_nc_ms_excecao",
                table: "cestncm",
                columns: new[] { "nc_ms_codigo", "nc_ms_excecao" },
                principalTable: "ncms",
                principalColumns: new[] { "codigo", "excecao" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_product_ncms_ncm_codigo_ncm_excecao",
                table: "product",
                columns: new[] { "ncm_codigo", "ncm_excecao" },
                principalTable: "ncms",
                principalColumns: new[] { "codigo", "excecao" });
        }
    }
}
