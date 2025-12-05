using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class autoincrementShortID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SEQUENCE \"PersonBaseModelSequence\" CASCADE;");

            migrationBuilder.CreateSequence(
                name: "BaseModelSequence");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "TaxClassification",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Supplier",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"PersonBaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Subgroup",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Store",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"PersonBaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "State",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Section",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "ProductSupplier",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "ProductPrice",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Product",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "NCMCest",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "NCM",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Group",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "EAN",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "CST",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Client",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"PersonBaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "City",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Cest",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Brand",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"BaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "BaseModelSequence");

            migrationBuilder.CreateSequence(
                name: "PersonBaseModelSequence");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "TaxClassification",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Supplier",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"PersonBaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Subgroup",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Store",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"PersonBaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "State",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Section",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "ProductSupplier",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "ProductPrice",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Product",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "NCMCest",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "NCM",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Group",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "EAN",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "CST",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Client",
                type: "integer",
                nullable: false,
                defaultValueSql: "nextval('\"PersonBaseModelSequence\"')",
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "City",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Cest",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");

            migrationBuilder.AlterColumn<int>(
                name: "ShortId",
                table: "Brand",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValueSql: "nextval('\"BaseModelSequence\"')");
        }
    }
}
