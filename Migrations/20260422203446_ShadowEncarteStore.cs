using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class ShadowEncarteStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Store_Encarte_EncarteId",
                table: "Store");

            migrationBuilder.DropIndex(
                name: "IX_Store_EncarteId",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "EncarteId",
                table: "Store");

            migrationBuilder.DropColumn(
                name: "StoreId",
                table: "Encarte");

            migrationBuilder.CreateTable(
                name: "EncarteStore",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    EncarteId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncarteStore", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncarteStore_Encarte_EncarteId",
                        column: x => x.EncarteId,
                        principalTable: "Encarte",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EncarteStore_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_EncarteId",
                table: "EncarteStore",
                column: "EncarteId");

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_Status_CreatedAt",
                table: "EncarteStore",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_StoreId",
                table: "EncarteStore",
                column: "StoreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EncarteStore");

            migrationBuilder.AddColumn<Guid>(
                name: "EncarteId",
                table: "Store",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StoreId",
                table: "Encarte",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Store_EncarteId",
                table: "Store",
                column: "EncarteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Store_Encarte_EncarteId",
                table: "Store",
                column: "EncarteId",
                principalTable: "Encarte",
                principalColumn: "Id");
        }
    }
}
