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
            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableA_TableAId",
                table: "CST");

            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableB_TableBId",
                table: "CST");

            migrationBuilder.RenameColumn(
                name: "TableBId",
                table: "CST",
                newName: "TableBId1");

            migrationBuilder.RenameColumn(
                name: "TableAId",
                table: "CST",
                newName: "TableAId1");

            migrationBuilder.RenameIndex(
                name: "IX_CST_TableBId",
                table: "CST",
                newName: "IX_CST_TableBId1");

            migrationBuilder.RenameIndex(
                name: "IX_CST_TableAId",
                table: "CST",
                newName: "IX_CST_TableAId1");

            migrationBuilder.AddColumn<Guid>(
                name: "ImpostoFederalId",
                table: "Product",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TabelaBPisCofins",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(2)", nullable: false),
                    Descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaBPisCofins", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "ImpostoFederal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao = table.Column<string>(type: "text", nullable: false),
                    CstPisSaidaId = table.Column<string>(type: "varchar(2)", nullable: false),
                    CstPisEntradaId = table.Column<string>(type: "varchar(2)", nullable: false),
                    AliqPisSaida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    AliqPisEntrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    CstCofinsSaidaId = table.Column<string>(type: "varchar(2)", nullable: false),
                    CstCofinsEntradaId = table.Column<string>(type: "varchar(2)", nullable: false),
                    AliqCofinsSaida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    AliqCofinsEntrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImpostoFederal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImpostoFederal_TabelaBPisCofins_CstCofinsEntradaId",
                        column: x => x.CstCofinsEntradaId,
                        principalTable: "TabelaBPisCofins",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ImpostoFederal_TabelaBPisCofins_CstCofinsSaidaId",
                        column: x => x.CstCofinsSaidaId,
                        principalTable: "TabelaBPisCofins",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ImpostoFederal_TabelaBPisCofins_CstPisEntradaId",
                        column: x => x.CstPisEntradaId,
                        principalTable: "TabelaBPisCofins",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ImpostoFederal_TabelaBPisCofins_CstPisSaidaId",
                        column: x => x.CstPisSaidaId,
                        principalTable: "TabelaBPisCofins",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_ImpostoFederalId",
                table: "Product",
                column: "ImpostoFederalId");

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_CstCofinsEntradaId",
                table: "ImpostoFederal",
                column: "CstCofinsEntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_CstCofinsSaidaId",
                table: "ImpostoFederal",
                column: "CstCofinsSaidaId");

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_CstPisEntradaId",
                table: "ImpostoFederal",
                column: "CstPisEntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_CstPisSaidaId",
                table: "ImpostoFederal",
                column: "CstPisSaidaId");

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_ShortId",
                table: "ImpostoFederal",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImpostoFederal_Status_CreatedAt",
                table: "ImpostoFederal",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableA_TableAId1",
                table: "CST",
                column: "TableAId1",
                principalTable: "TableA",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableB_TableBId1",
                table: "CST",
                column: "TableBId1",
                principalTable: "TableB",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ImpostoFederal_ImpostoFederalId",
                table: "Product",
                column: "ImpostoFederalId",
                principalTable: "ImpostoFederal",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableA_TableAId1",
                table: "CST");

            migrationBuilder.DropForeignKey(
                name: "FK_CST_TableB_TableBId1",
                table: "CST");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ImpostoFederal_ImpostoFederalId",
                table: "Product");

            migrationBuilder.DropTable(
                name: "ImpostoFederal");

            migrationBuilder.DropTable(
                name: "TabelaBPisCofins");

            migrationBuilder.DropIndex(
                name: "IX_Product_ImpostoFederalId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "ImpostoFederalId",
                table: "Product");

            migrationBuilder.RenameColumn(
                name: "TableBId1",
                table: "CST",
                newName: "TableBId");

            migrationBuilder.RenameColumn(
                name: "TableAId1",
                table: "CST",
                newName: "TableAId");

            migrationBuilder.RenameIndex(
                name: "IX_CST_TableBId1",
                table: "CST",
                newName: "IX_CST_TableBId");

            migrationBuilder.RenameIndex(
                name: "IX_CST_TableAId1",
                table: "CST",
                newName: "IX_CST_TableAId");

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableA_TableAId",
                table: "CST",
                column: "TableAId",
                principalTable: "TableA",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CST_TableB_TableBId",
                table: "CST",
                column: "TableBId",
                principalTable: "TableB",
                principalColumn: "Id");
        }
    }
}
