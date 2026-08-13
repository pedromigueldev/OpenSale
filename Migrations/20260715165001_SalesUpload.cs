using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OpenSale.Migrations
{
    /// <inheritdoc />
    public partial class SalesUpload : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FiscalDataUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "text", nullable: false),
                    Series = table.Column<int>(type: "integer", nullable: false),
                    AccessKey = table.Column<string>(type: "text", nullable: true),
                    SefazStatus = table.Column<int>(type: "integer", nullable: true),
                    Protocol = table.Column<string>(type: "text", nullable: false),
                    ReturnReason = table.Column<string>(type: "text", nullable: false),
                    XmlContent = table.Column<string>(type: "text", nullable: false),
                    XmlHash = table.Column<string>(type: "text", nullable: false),
                    EmissionDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AuthorizationDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancellationDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancellationProtocol = table.Column<string>(type: "text", nullable: false),
                    CancellationReason = table.Column<string>(type: "text", nullable: false),
                    CancellationXml = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalDataUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaleHeaderUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StoreId = table.Column<int>(type: "integer", nullable: false),
                    PosNumber = table.Column<int>(type: "integer", nullable: false),
                    SaleDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SequentialNumber = table.Column<int>(type: "integer", nullable: false),
                    OperationType = table.Column<int>(type: "integer", nullable: false),
                    FiscalDocumentType = table.Column<string>(type: "text", nullable: false),
                    SaleStatus = table.Column<int>(type: "integer", nullable: false),
                    GrossTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    DiscountTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    AdditionTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    NetTotal = table.Column<decimal>(type: "numeric", nullable: false),
                    ClientId = table.Column<int>(type: "integer", nullable: true),
                    CpfOnInvoice = table.Column<string>(type: "text", nullable: false),
                    OrderOrigin = table.Column<string>(type: "text", nullable: false),
                    Operator = table.Column<string>(type: "text", nullable: false),
                    Observation = table.Column<string>(type: "text", nullable: false),
                    OpeningDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClosingDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleHeaderUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalePaymentUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PaymentSequential = table.Column<int>(type: "integer", nullable: false),
                    PaymentMethod = table.Column<int>(type: "integer", nullable: false),
                    AmountReceived = table.Column<decimal>(type: "numeric", nullable: false),
                    Change = table.Column<decimal>(type: "numeric", nullable: false),
                    Nsu = table.Column<string>(type: "text", nullable: false),
                    AuthorizationCode = table.Column<string>(type: "text", nullable: false),
                    CardBrand = table.Column<string>(type: "text", nullable: false),
                    Installments = table.Column<int>(type: "integer", nullable: true),
                    TxId = table.Column<string>(type: "text", nullable: false),
                    E2EId = table.Column<string>(type: "text", nullable: false),
                    AcquirerCnpj = table.Column<string>(type: "text", nullable: false),
                    TefTransactionId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalePaymentUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TefTransactionUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PosNumber = table.Column<int>(type: "integer", nullable: false),
                    TefDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TefSequential = table.Column<int>(type: "integer", nullable: false),
                    PaymentSequential = table.Column<int>(type: "integer", nullable: true),
                    TefOrderId = table.Column<string>(type: "text", nullable: false),
                    Modality = table.Column<int>(type: "integer", nullable: true),
                    PaymentMethod = table.Column<string>(type: "text", nullable: false),
                    TransactionType = table.Column<int>(type: "integer", nullable: true),
                    Installments = table.Column<int>(type: "integer", nullable: true),
                    TefStatus = table.Column<int>(type: "integer", nullable: false),
                    CancellationReason = table.Column<string>(type: "text", nullable: false),
                    Nsu = table.Column<string>(type: "text", nullable: false),
                    AuthorizationCode = table.Column<string>(type: "text", nullable: false),
                    CardBrand = table.Column<string>(type: "text", nullable: false),
                    AcquirerCnpj = table.Column<string>(type: "text", nullable: false),
                    SaleHeaderId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TefTransactionUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaleUploads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    HeaderId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    FiscalDataId = table.Column<Guid>(type: "uuid", nullable: true),
                    TefTransactionId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleUploads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleUploads_FiscalDataUpload_FiscalDataId",
                        column: x => x.FiscalDataId,
                        principalTable: "FiscalDataUpload",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SaleUploads_SaleHeaderUpload_HeaderId",
                        column: x => x.HeaderId,
                        principalTable: "SaleHeaderUpload",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleUploads_SalePaymentUpload_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "SalePaymentUpload",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SaleUploads_TefTransactionUpload_TefTransactionId",
                        column: x => x.TefTransactionId,
                        principalTable: "TefTransactionUpload",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SaleItemUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"BaseModelSequence\"')"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ItemSequential = table.Column<int>(type: "integer", nullable: false),
                    ProductId = table.Column<int>(type: "integer", nullable: true),
                    Ean = table.Column<string>(type: "text", nullable: false),
                    ProductDescription = table.Column<string>(type: "text", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    Discount = table.Column<decimal>(type: "numeric", nullable: false),
                    Addition = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalItem = table.Column<decimal>(type: "numeric", nullable: false),
                    IsCancelled = table.Column<bool>(type: "boolean", nullable: false),
                    Ncm = table.Column<string>(type: "text", nullable: false),
                    Cest = table.Column<string>(type: "text", nullable: false),
                    Cfop = table.Column<string>(type: "text", nullable: false),
                    Cst = table.Column<string>(type: "text", nullable: false),
                    Csosn = table.Column<string>(type: "text", nullable: false),
                    TaxClassification = table.Column<string>(type: "text", nullable: false),
                    PisAliquot = table.Column<string>(type: "text", nullable: false),
                    CofinsAliquot = table.Column<string>(type: "text", nullable: false),
                    IcmsAliquot = table.Column<decimal>(type: "numeric", nullable: false),
                    SaleUploadId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItemUpload", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleItemUpload_SaleUploads_SaleUploadId",
                        column: x => x.SaleUploadId,
                        principalTable: "SaleUploads",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FiscalDataUpload_Status_CreatedAt",
                table: "FiscalDataUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleHeaderUpload_Status_CreatedAt",
                table: "SaleHeaderUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemUpload_SaleUploadId",
                table: "SaleItemUpload",
                column: "SaleUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemUpload_Status_CreatedAt",
                table: "SaleItemUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SalePaymentUpload_Status_CreatedAt",
                table: "SalePaymentUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_FiscalDataId",
                table: "SaleUploads",
                column: "FiscalDataId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_HeaderId",
                table: "SaleUploads",
                column: "HeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_PaymentId",
                table: "SaleUploads",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_Status_CreatedAt",
                table: "SaleUploads",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_TefTransactionId",
                table: "SaleUploads",
                column: "TefTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_TefTransactionUpload_Status_CreatedAt",
                table: "TefTransactionUpload",
                columns: new[] { "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleItemUpload");

            migrationBuilder.DropTable(
                name: "SaleUploads");

            migrationBuilder.DropTable(
                name: "FiscalDataUpload");

            migrationBuilder.DropTable(
                name: "SaleHeaderUpload");

            migrationBuilder.DropTable(
                name: "SalePaymentUpload");

            migrationBuilder.DropTable(
                name: "TefTransactionUpload");
        }
    }
}
