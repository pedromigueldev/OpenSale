using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class DebtExtraFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debt_AccountChartRegister_AccountPlanId",
                table: "Debt");

            migrationBuilder.RenameColumn(
                name: "AccountPlanId",
                table: "Debt",
                newName: "AccountChartRegisterId");

            migrationBuilder.RenameIndex(
                name: "IX_Debt_AccountPlanId",
                table: "Debt",
                newName: "IX_Debt_AccountChartRegisterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debt_AccountChartRegister_AccountChartRegisterId",
                table: "Debt",
                column: "AccountChartRegisterId",
                principalTable: "AccountChartRegister",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Debt_AccountChartRegister_AccountChartRegisterId",
                table: "Debt");

            migrationBuilder.RenameColumn(
                name: "AccountChartRegisterId",
                table: "Debt",
                newName: "AccountPlanId");

            migrationBuilder.RenameIndex(
                name: "IX_Debt_AccountChartRegisterId",
                table: "Debt",
                newName: "IX_Debt_AccountPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Debt_AccountChartRegister_AccountPlanId",
                table: "Debt",
                column: "AccountPlanId",
                principalTable: "AccountChartRegister",
                principalColumn: "Id");
        }
    }
}
