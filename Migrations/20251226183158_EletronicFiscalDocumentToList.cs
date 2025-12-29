using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class EletronicFiscalDocumentToList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "TaxClassification"
                ALTER COLUMN "EletronicFiscalDocument"
                TYPE integer[]
                USING ARRAY["EletronicFiscalDocument"];
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "TaxClassification"
                ALTER COLUMN "EletronicFiscalDocument"
                TYPE integer
                USING "EletronicFiscalDocument"[1];
            """);
        }
    }
}
