using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class SimilarTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SimilarId",
                table: "Product",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Similar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Similar", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_SimilarId",
                table: "Product",
                column: "SimilarId");

            migrationBuilder.CreateIndex(
                name: "IX_Similar_Status_CreatedAt",
                table: "Similar",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Similar_SimilarId",
                table: "Product",
                column: "SimilarId",
                principalTable: "Similar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Similar_SimilarId",
                table: "Product");

            migrationBuilder.DropTable(
                name: "Similar");

            migrationBuilder.DropIndex(
                name: "IX_Product_SimilarId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "SimilarId",
                table: "Product");
        }
    }
}
