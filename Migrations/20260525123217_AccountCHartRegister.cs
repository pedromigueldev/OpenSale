using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class AccountCHartRegister : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountChartRegister",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    AccountChartRegisterLevel = table.Column<int>(type: "integer", nullable: false),
                    AcceptDirectLaunch = table.Column<bool>(type: "boolean", nullable: false),
                    AccountChartRegisterType = table.Column<int>(type: "integer", nullable: true),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountChartRegister", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountChartRegister_AccountChartRegister_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AccountChartRegister",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountChartRegister_ParentId",
                table: "AccountChartRegister",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountChartRegister_Status_CreatedAt",
                table: "AccountChartRegister",
                columns: new[] { "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountChartRegister");
        }
    }
}
