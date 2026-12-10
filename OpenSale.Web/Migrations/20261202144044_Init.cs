using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OpenSale.Web.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountChartRegister",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    AccountChartRegisterLevel = table.Column<int>(type: "integer", nullable: false),
                    AcceptDirectLaunch = table.Column<bool>(type: "boolean", nullable: false),
                    AccountChartRegisterType = table.Column<int>(type: "integer", nullable: true),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Brand",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brand", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cest",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CestId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cfop",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "char(4)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cfop", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactName = table.Column<string>(type: "text", nullable: false),
                    CreditLimit = table.Column<decimal>(type: "numeric", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PersonType = table.Column<int>(type: "integer", nullable: false),
                    Document = table.Column<string>(type: "text", nullable: false),
                    IERG = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ShortName = table.Column<string>(type: "text", nullable: false),
                    ZipCode = table.Column<string>(type: "text", nullable: false),
                    StreetName = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Neighborhood = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    IbgeId = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Whatsapp = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Encarte",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    EncarteStatus = table.Column<int>(type: "integer", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encarte", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FiscalDataUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    CancellationXml = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalDataUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NCM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NCMId = table.Column<string>(type: "text", nullable: false),
                    Exeption = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    FederalTaxRate = table.Column<decimal>(type: "numeric", nullable: false),
                    StateTaxRate = table.Column<decimal>(type: "numeric", nullable: false),
                    CityTaxRate = table.Column<decimal>(type: "numeric", nullable: false),
                    InitialTerm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndTerm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Serial = table.Column<string>(type: "text", nullable: false),
                    Version = table.Column<string>(type: "text", nullable: false),
                    Origin = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NCM", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentOptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    DescriptionNF = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    EnableChange = table.Column<bool>(type: "boolean", nullable: false),
                    EnablePayment = table.Column<bool>(type: "boolean", nullable: false),
                    EnableReceiving = table.Column<bool>(type: "boolean", nullable: false),
                    EnableGenerateFinancials = table.Column<bool>(type: "boolean", nullable: false),
                    EnableCheckLimit = table.Column<bool>(type: "boolean", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentOptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductUnit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DescriptionReduced = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false),
                    Description = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaleHeaderUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    ClosingDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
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
                    TefTransactionId = table.Column<int>(type: "integer", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalePaymentUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Section",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Section", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Similar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Similar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "State",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FederalUnityCode = table.Column<int>(type: "integer", nullable: false),
                    UnityName = table.Column<string>(type: "text", nullable: false),
                    UnityShortName = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_State", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Store",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CRT = table.Column<int>(type: "integer", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PersonType = table.Column<int>(type: "integer", nullable: false),
                    Document = table.Column<string>(type: "text", nullable: false),
                    IERG = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ShortName = table.Column<string>(type: "text", nullable: false),
                    ZipCode = table.Column<string>(type: "text", nullable: false),
                    StreetName = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Neighborhood = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    IbgeId = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Whatsapp = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Store", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaxType = table.Column<int>(type: "integer", nullable: false),
                    IsTransportCompany = table.Column<bool>(type: "boolean", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PersonType = table.Column<int>(type: "integer", nullable: false),
                    Document = table.Column<string>(type: "text", nullable: false),
                    IERG = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ShortName = table.Column<string>(type: "text", nullable: false),
                    ZipCode = table.Column<string>(type: "text", nullable: false),
                    StreetName = table.Column<string>(type: "text", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    Neighborhood = table.Column<string>(type: "text", nullable: false),
                    State = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    IbgeId = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Whatsapp = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.Id);
                });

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
                name: "TableA",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(1)", nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableA", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "TableB",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(2)", nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TefTransactionUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    SaleHeaderId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TefTransactionUpload", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserPasskeys",
                columns: table => new
                {
                    CredentialId = table.Column<byte[]>(type: "bytea", maxLength: 1024, nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Data = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserPasskeys", x => x.CredentialId);
                    table.ForeignKey(
                        name: "FK_AspNetUserPasskeys_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CestNCM",
                columns: table => new
                {
                    CestsId = table.Column<Guid>(type: "uuid", nullable: false),
                    NCMsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CestNCM", x => new { x.CestsId, x.NCMsId });
                    table.ForeignKey(
                        name: "FK_CestNCM_Cest_CestsId",
                        column: x => x.CestsId,
                        principalTable: "Cest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CestNCM_NCM_NCMsId",
                        column: x => x.NCMsId,
                        principalTable: "NCM",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Group",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Group_Section_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "City",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FederalUnityCode = table.Column<int>(type: "integer", nullable: false),
                    UnityName = table.Column<string>(type: "text", nullable: false),
                    CityCode = table.Column<int>(type: "integer", nullable: false),
                    CityName = table.Column<string>(type: "text", nullable: false),
                    StateId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_City", x => x.Id);
                    table.ForeignKey(
                        name: "FK_City_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CurrentAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: true),
                    BankId = table.Column<Guid>(type: "uuid", nullable: true),
                    Agency = table.Column<string>(type: "text", nullable: true),
                    Account = table.Column<string>(type: "text", nullable: true),
                    Operation = table.Column<string>(type: "text", nullable: true),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrentAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CurrentAccounts_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CurrentAccounts_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EncarteStore",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    EncarteId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    RemainingBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    Situation = table.Column<int>(type: "integer", nullable: false),
                    DocumentNumber = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedByUser = table.Column<string>(type: "text", nullable: true),
                    Observation = table.Column<string>(type: "text", nullable: true),
                    AccountChartRegisterId = table.Column<Guid>(type: "uuid", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_AccountChartRegister_AccountChartRegisterId",
                        column: x => x.AccountChartRegisterId,
                        principalTable: "AccountChartRegister",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payment_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payment_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockLocation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FlowDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockLocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockLocation_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Subsystems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MachineName = table.Column<string>(type: "text", nullable: false),
                    StoreShortId = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Version = table.Column<string>(type: "text", nullable: true),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    APIKey = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subsystems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subsystems_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Debt",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    RemainingBalance = table.Column<decimal>(type: "numeric", nullable: false),
                    Situation = table.Column<int>(type: "integer", nullable: false),
                    DocumentNumber = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedByUser = table.Column<string>(type: "text", nullable: true),
                    Observation = table.Column<string>(type: "text", nullable: true),
                    AccountChartRegisterId = table.Column<Guid>(type: "uuid", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Debt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Debt_AccountChartRegister_AccountChartRegisterId",
                        column: x => x.AccountChartRegisterId,
                        principalTable: "AccountChartRegister",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Debt_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Debt_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateTable(
                name: "CST",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CSTCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TableAId = table.Column<string>(type: "varchar(1)", nullable: true),
                    TableBId = table.Column<string>(type: "varchar(2)", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CST", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CST_TableA_TableAId",
                        column: x => x.TableAId,
                        principalTable: "TableA",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_CST_TableB_TableBId",
                        column: x => x.TableBId,
                        principalTable: "TableB",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaxClassification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TableAId = table.Column<string>(type: "varchar(1)", nullable: true),
                    TableBId = table.Column<string>(type: "varchar(2)", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    TaxBaseReduction = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxRateReduction = table.Column<decimal>(type: "numeric", nullable: false),
                    TaxIndicator = table.Column<int>(type: "integer", nullable: false),
                    EletronicFiscalDocument = table.Column<int[]>(type: "integer[]", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxClassification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxClassification_TableA_TableAId",
                        column: x => x.TableAId,
                        principalTable: "TableA",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_TaxClassification_TableB_TableBId",
                        column: x => x.TableBId,
                        principalTable: "TableB",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tributacao",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao = table.Column<string>(type: "text", nullable: false),
                    TabelaASaidaId = table.Column<string>(type: "varchar(1)", nullable: true),
                    TabelaAEntradaId = table.Column<string>(type: "varchar(1)", nullable: true),
                    TabelaBSaidaId = table.Column<string>(type: "varchar(2)", nullable: true),
                    TabelaBEntradaId = table.Column<string>(type: "varchar(2)", nullable: true),
                    AliquotaSaida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    AliquotaEntrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    CfopSaidaId = table.Column<string>(type: "char(4)", nullable: true),
                    CfopEntradaId = table.Column<string>(type: "char(4)", nullable: true),
                    CsosnSaida = table.Column<string>(type: "varchar(4)", nullable: false),
                    CsosnEntrada = table.Column<string>(type: "varchar(4)", nullable: false),
                    AliquotaReducaoSaida = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    AliquotaReducaoEntrada = table.Column<decimal>(type: "numeric(7,4)", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tributacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tributacao_Cfop_CfopEntradaId",
                        column: x => x.CfopEntradaId,
                        principalTable: "Cfop",
                        principalColumn: "Codigo");
                    table.ForeignKey(
                        name: "FK_Tributacao_Cfop_CfopSaidaId",
                        column: x => x.CfopSaidaId,
                        principalTable: "Cfop",
                        principalColumn: "Codigo");
                    table.ForeignKey(
                        name: "FK_Tributacao_TableA_TabelaAEntradaId",
                        column: x => x.TabelaAEntradaId,
                        principalTable: "TableA",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Tributacao_TableA_TabelaASaidaId",
                        column: x => x.TabelaASaidaId,
                        principalTable: "TableA",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Tributacao_TableB_TabelaBEntradaId",
                        column: x => x.TabelaBEntradaId,
                        principalTable: "TableB",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tributacao_TableB_TabelaBSaidaId",
                        column: x => x.TabelaBSaidaId,
                        principalTable: "TableB",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SaleUploads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HeaderId = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    FiscalDataId = table.Column<Guid>(type: "uuid", nullable: true),
                    TefTransactionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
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
                name: "Subgroup",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subgroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subgroup_Group_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CurrentAccountMovements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    MovementType = table.Column<int>(type: "integer", nullable: false),
                    PaymentReason = table.Column<int>(type: "integer", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    CreatedByUser = table.Column<string>(type: "text", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrentAccountMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CurrentAccountMovements_CurrentAccounts_CurrentAccountId",
                        column: x => x.CurrentAccountId,
                        principalTable: "CurrentAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockRequest",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    OriginStockLocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    DestinationStockLocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequest_StockLocation_DestinationStockLocationId",
                        column: x => x.DestinationStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StockRequest_StockLocation_OriginStockLocationId",
                        column: x => x.OriginStockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SaleItemUpload",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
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
                    PisAliquot = table.Column<decimal>(type: "numeric", nullable: false),
                    CofinsAliquot = table.Column<decimal>(type: "numeric", nullable: false),
                    IcmsAliquot = table.Column<decimal>(type: "numeric", nullable: false),
                    SaleUploadId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    DescriptionReduced = table.Column<string>(type: "text", nullable: false),
                    SaleQuantity = table.Column<decimal>(type: "numeric", nullable: false),
                    PurchaseQuantity = table.Column<decimal>(type: "numeric", nullable: false),
                    HasStock = table.Column<bool>(type: "boolean", nullable: false),
                    IsFractioned = table.Column<bool>(type: "boolean", nullable: false),
                    HasScaleIntegration = table.Column<bool>(type: "boolean", nullable: false),
                    HasPDVIntegration = table.Column<bool>(type: "boolean", nullable: false),
                    MaxDiscount = table.Column<decimal>(type: "numeric", nullable: false),
                    InactivationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MinStock = table.Column<decimal>(type: "numeric", nullable: false),
                    MaxStock = table.Column<decimal>(type: "numeric", nullable: false),
                    NetWeight = table.Column<decimal>(type: "numeric", nullable: false),
                    GrossWeight = table.Column<decimal>(type: "numeric", nullable: false),
                    Image = table.Column<byte[]>(type: "bytea", nullable: false),
                    BrandId = table.Column<Guid>(type: "uuid", nullable: true),
                    SectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubgroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    CSTId = table.Column<Guid>(type: "uuid", nullable: true),
                    TaxClassificationId = table.Column<Guid>(type: "uuid", nullable: true),
                    ImpostoFederalId = table.Column<Guid>(type: "uuid", nullable: true),
                    NCMId = table.Column<Guid>(type: "uuid", nullable: true),
                    CestId = table.Column<Guid>(type: "uuid", nullable: true),
                    SaleUnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    PurchaseUnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    TributacaoId = table.Column<Guid>(type: "uuid", nullable: true),
                    SimilarId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_Brand_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brand",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_CST_CSTId",
                        column: x => x.CSTId,
                        principalTable: "CST",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Cest_CestId",
                        column: x => x.CestId,
                        principalTable: "Cest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Group_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Group",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_ImpostoFederal_ImpostoFederalId",
                        column: x => x.ImpostoFederalId,
                        principalTable: "ImpostoFederal",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_NCM_NCMId",
                        column: x => x.NCMId,
                        principalTable: "NCM",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_ProductUnit_PurchaseUnitId",
                        column: x => x.PurchaseUnitId,
                        principalTable: "ProductUnit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_ProductUnit_SaleUnitId",
                        column: x => x.SaleUnitId,
                        principalTable: "ProductUnit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Section_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Section",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Similar_SimilarId",
                        column: x => x.SimilarId,
                        principalTable: "Similar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Subgroup_SubgroupId",
                        column: x => x.SubgroupId,
                        principalTable: "Subgroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_TaxClassification_TaxClassificationId",
                        column: x => x.TaxClassificationId,
                        principalTable: "TaxClassification",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Product_Tributacao_TributacaoId",
                        column: x => x.TributacaoId,
                        principalTable: "Tributacao",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EAN",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EANString = table.Column<string>(type: "text", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Factor = table.Column<decimal>(type: "numeric", nullable: false),
                    IsTaxValid = table.Column<bool>(type: "boolean", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EAN", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EAN_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EncarteItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    EncarteId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EncarteItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EncarteItem_Encarte_EncarteId",
                        column: x => x.EncarteId,
                        principalTable: "Encarte",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EncarteItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductPrice",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cost = table.Column<decimal>(type: "numeric", nullable: false),
                    Markup = table.Column<decimal>(type: "numeric", nullable: false),
                    OfferPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    SalePrice = table.Column<decimal>(type: "numeric", nullable: false),
                    Markup2 = table.Column<decimal>(type: "numeric", nullable: false),
                    OfferPrice2 = table.Column<decimal>(type: "numeric", nullable: false),
                    SalePrice2 = table.Column<decimal>(type: "numeric", nullable: false),
                    MinQuantitySale2 = table.Column<decimal>(type: "numeric", nullable: false),
                    Markup3 = table.Column<decimal>(type: "numeric", nullable: false),
                    OfferPrice3 = table.Column<decimal>(type: "numeric", nullable: false),
                    SalePrice3 = table.Column<decimal>(type: "numeric", nullable: false),
                    MinQuantitySale3 = table.Column<decimal>(type: "numeric", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPrice_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductPrice_Store_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Store",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSupplier",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierSaleUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    Multiplier = table.Column<decimal>(type: "numeric", nullable: false),
                    ProductSupplierRefCode = table.Column<string>(type: "text", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSupplier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSupplier_ProductUnit_SupplierSaleUnitId",
                        column: x => x.SupplierSaleUnitId,
                        principalTable: "ProductUnit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductSupplier_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductSupplier_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stock",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    StockLocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentQuantity = table.Column<decimal>(type: "numeric", nullable: false),
                    MinStock = table.Column<decimal>(type: "numeric", nullable: false),
                    MaxStock = table.Column<decimal>(type: "numeric", nullable: false),
                    LastFlowDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stock", x => new { x.ProductId, x.StockLocationId });
                    table.ForeignKey(
                        name: "FK_Stock_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stock_StockLocation_StockLocationId",
                        column: x => x.StockLocationId,
                        principalTable: "StockLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockRequestItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    StockRequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockRequestItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockRequestItem_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockRequestItem_StockRequest_StockRequestId",
                        column: x => x.StockRequestId,
                        principalTable: "StockRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StockFlows",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StockProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    StockLocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    FlowDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    FlowKind = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Doc = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ShortId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockFlows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockFlows_Stock_StockProductId_StockLocationId",
                        columns: x => new { x.StockProductId, x.StockLocationId },
                        principalTable: "Stock",
                        principalColumns: new[] { "ProductId", "StockLocationId" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountChartRegister_ParentId",
                table: "AccountChartRegister",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountChartRegister_ShortId",
                table: "AccountChartRegister",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountChartRegister_Status_CreatedAt",
                table: "AccountChartRegister",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserPasskeys_UserId",
                table: "AspNetUserPasskeys",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Banks_ShortId",
                table: "Banks",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Banks_Status_CreatedAt",
                table: "Banks",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Brand_ShortId",
                table: "Brand",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brand_Status_CreatedAt",
                table: "Brand",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Cest_ShortId",
                table: "Cest",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cest_Status_CreatedAt",
                table: "Cest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CestNCM_NCMsId",
                table: "CestNCM",
                column: "NCMsId");

            migrationBuilder.CreateIndex(
                name: "IX_Cfop_ShortId",
                table: "Cfop",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cfop_Status_CreatedAt",
                table: "Cfop",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_City_ShortId",
                table: "City",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_City_StateId",
                table: "City",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_City_Status_CreatedAt",
                table: "City",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Client_ShortId",
                table: "Client",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Client_Status_CreatedAt",
                table: "Client",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CST_ShortId",
                table: "CST",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CST_Status_CreatedAt",
                table: "CST",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CST_TableAId",
                table: "CST",
                column: "TableAId");

            migrationBuilder.CreateIndex(
                name: "IX_CST_TableBId",
                table: "CST",
                column: "TableBId");

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccountMovements_CurrentAccountId",
                table: "CurrentAccountMovements",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccountMovements_ShortId",
                table: "CurrentAccountMovements",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccountMovements_Status_CreatedAt",
                table: "CurrentAccountMovements",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccounts_BankId",
                table: "CurrentAccounts",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccounts_ShortId",
                table: "CurrentAccounts",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccounts_Status_CreatedAt",
                table: "CurrentAccounts",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CurrentAccounts_StoreId",
                table: "CurrentAccounts",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Debt_AccountChartRegisterId",
                table: "Debt",
                column: "AccountChartRegisterId");

            migrationBuilder.CreateIndex(
                name: "IX_Debt_ShortId",
                table: "Debt",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Debt_Status_CreatedAt",
                table: "Debt",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Debt_StoreId",
                table: "Debt",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Debt_SupplierId",
                table: "Debt",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_EAN_ProductId",
                table: "EAN",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_EAN_ShortId",
                table: "EAN",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EAN_Status_CreatedAt",
                table: "EAN",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Encarte_ShortId",
                table: "Encarte",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Encarte_Status_CreatedAt",
                table: "Encarte",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EncarteItem_EncarteId",
                table: "EncarteItem",
                column: "EncarteId");

            migrationBuilder.CreateIndex(
                name: "IX_EncarteItem_ProductId",
                table: "EncarteItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_EncarteItem_ShortId",
                table: "EncarteItem",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EncarteItem_Status_CreatedAt",
                table: "EncarteItem",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_EncarteId",
                table: "EncarteStore",
                column: "EncarteId");

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_ShortId",
                table: "EncarteStore",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_Status_CreatedAt",
                table: "EncarteStore",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EncarteStore_StoreId",
                table: "EncarteStore",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalDataUpload_ShortId",
                table: "FiscalDataUpload",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FiscalDataUpload_Status_CreatedAt",
                table: "FiscalDataUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Group_SectionId",
                table: "Group",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Group_ShortId",
                table: "Group",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Group_Status_CreatedAt",
                table: "Group",
                columns: new[] { "Status", "CreatedAt" });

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

            migrationBuilder.CreateIndex(
                name: "IX_NCM_ShortId",
                table: "NCM",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NCM_Status_CreatedAt",
                table: "NCM",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_AccountChartRegisterId",
                table: "Payment",
                column: "AccountChartRegisterId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ClientId",
                table: "Payment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ShortId",
                table: "Payment",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Status_CreatedAt",
                table: "Payment",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_StoreId",
                table: "Payment",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentOptions_ShortId",
                table: "PaymentOptions",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentOptions_Status_CreatedAt",
                table: "PaymentOptions",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentType_ShortId",
                table: "PaymentType",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentType_Status_CreatedAt",
                table: "PaymentType",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Product_BrandId",
                table: "Product",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CestId",
                table: "Product",
                column: "CestId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CSTId",
                table: "Product",
                column: "CSTId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_GroupId",
                table: "Product",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_ImpostoFederalId",
                table: "Product",
                column: "ImpostoFederalId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_NCMId",
                table: "Product",
                column: "NCMId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_PurchaseUnitId",
                table: "Product",
                column: "PurchaseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_SaleUnitId",
                table: "Product",
                column: "SaleUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_SectionId",
                table: "Product",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_ShortId",
                table: "Product",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_SimilarId",
                table: "Product",
                column: "SimilarId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Status_CreatedAt",
                table: "Product",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Product_SubgroupId",
                table: "Product",
                column: "SubgroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_TaxClassificationId",
                table: "Product",
                column: "TaxClassificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_TributacaoId",
                table: "Product",
                column: "TributacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_ProductId",
                table: "ProductPrice",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_ShortId",
                table: "ProductPrice",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_Status_CreatedAt",
                table: "ProductPrice",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_StoreId",
                table: "ProductPrice",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_ProductId",
                table: "ProductSupplier",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_ShortId",
                table: "ProductSupplier",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_Status_CreatedAt",
                table: "ProductSupplier",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_SupplierId",
                table: "ProductSupplier",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_SupplierSaleUnitId",
                table: "ProductSupplier",
                column: "SupplierSaleUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_ShortId",
                table: "ProductUnit",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_Status_CreatedAt",
                table: "ProductUnit",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleHeaderUpload_ShortId",
                table: "SaleHeaderUpload",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleHeaderUpload_Status_CreatedAt",
                table: "SaleHeaderUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleHeaderUpload_StoreId_PosNumber_SaleDate_SequentialNumber",
                table: "SaleHeaderUpload",
                columns: new[] { "StoreId", "PosNumber", "SaleDate", "SequentialNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemUpload_SaleUploadId",
                table: "SaleItemUpload",
                column: "SaleUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemUpload_ShortId",
                table: "SaleItemUpload",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleItemUpload_Status_CreatedAt",
                table: "SaleItemUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SalePaymentUpload_ShortId",
                table: "SalePaymentUpload",
                column: "ShortId",
                unique: true);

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
                name: "IX_SaleUploads_ShortId",
                table: "SaleUploads",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_Status_CreatedAt",
                table: "SaleUploads",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleUploads_TefTransactionId",
                table: "SaleUploads",
                column: "TefTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Section_ShortId",
                table: "Section",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Section_Status_CreatedAt",
                table: "Section",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Similar_ShortId",
                table: "Similar",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Similar_Status_CreatedAt",
                table: "Similar",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_State_ShortId",
                table: "State",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_State_Status_CreatedAt",
                table: "State",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Stock_Status_CreatedAt",
                table: "Stock",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Stock_StockLocationId",
                table: "Stock",
                column: "StockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_ShortId",
                table: "StockFlows",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_Status_CreatedAt",
                table: "StockFlows",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockFlows_StockProductId_StockLocationId",
                table: "StockFlows",
                columns: new[] { "StockProductId", "StockLocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockLocation_ShortId",
                table: "StockLocation",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockLocation_Status_CreatedAt",
                table: "StockLocation",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockLocation_StoreId",
                table: "StockLocation",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_DestinationStockLocationId",
                table: "StockRequest",
                column: "DestinationStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_OriginStockLocationId",
                table: "StockRequest",
                column: "OriginStockLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_ShortId",
                table: "StockRequest",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockRequest_Status_CreatedAt",
                table: "StockRequest",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_ProductId",
                table: "StockRequestItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_ShortId",
                table: "StockRequestItem",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_Status_CreatedAt",
                table: "StockRequestItem",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_StockRequestItem_StockRequestId",
                table: "StockRequestItem",
                column: "StockRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Store_ShortId",
                table: "Store",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Store_Status_CreatedAt",
                table: "Store",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Subgroup_GroupId",
                table: "Subgroup",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Subgroup_ShortId",
                table: "Subgroup",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subgroup_Status_CreatedAt",
                table: "Subgroup",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Subsystems_ShortId",
                table: "Subsystems",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subsystems_Status_CreatedAt",
                table: "Subsystems",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Subsystems_StoreId",
                table: "Subsystems",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_ShortId",
                table: "Supplier",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_Status_CreatedAt",
                table: "Supplier",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TableA_ShortId",
                table: "TableA",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableA_Status_CreatedAt",
                table: "TableA",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TableB_ShortId",
                table: "TableB",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableB_Status_CreatedAt",
                table: "TableB",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_ShortId",
                table: "TaxClassification",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_Status_CreatedAt",
                table: "TaxClassification",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_TableAId",
                table: "TaxClassification",
                column: "TableAId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxClassification_TableBId",
                table: "TaxClassification",
                column: "TableBId");

            migrationBuilder.CreateIndex(
                name: "IX_TefTransactionUpload_ShortId",
                table: "TefTransactionUpload",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TefTransactionUpload_Status_CreatedAt",
                table: "TefTransactionUpload",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_CfopEntradaId",
                table: "Tributacao",
                column: "CfopEntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_CfopSaidaId",
                table: "Tributacao",
                column: "CfopSaidaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_ShortId",
                table: "Tributacao",
                column: "ShortId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_Status_CreatedAt",
                table: "Tributacao",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_TabelaAEntradaId",
                table: "Tributacao",
                column: "TabelaAEntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_TabelaASaidaId",
                table: "Tributacao",
                column: "TabelaASaidaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_TabelaBEntradaId",
                table: "Tributacao",
                column: "TabelaBEntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tributacao_TabelaBSaidaId",
                table: "Tributacao",
                column: "TabelaBSaidaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserPasskeys");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CestNCM");

            migrationBuilder.DropTable(
                name: "City");

            migrationBuilder.DropTable(
                name: "CurrentAccountMovements");

            migrationBuilder.DropTable(
                name: "Debt");

            migrationBuilder.DropTable(
                name: "EAN");

            migrationBuilder.DropTable(
                name: "EncarteItem");

            migrationBuilder.DropTable(
                name: "EncarteStore");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "PaymentOptions");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "ProductPrice");

            migrationBuilder.DropTable(
                name: "ProductSupplier");

            migrationBuilder.DropTable(
                name: "SaleItemUpload");

            migrationBuilder.DropTable(
                name: "StockFlows");

            migrationBuilder.DropTable(
                name: "StockRequestItem");

            migrationBuilder.DropTable(
                name: "Subsystems");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "State");

            migrationBuilder.DropTable(
                name: "CurrentAccounts");

            migrationBuilder.DropTable(
                name: "Encarte");

            migrationBuilder.DropTable(
                name: "AccountChartRegister");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropTable(
                name: "SaleUploads");

            migrationBuilder.DropTable(
                name: "Stock");

            migrationBuilder.DropTable(
                name: "StockRequest");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropTable(
                name: "FiscalDataUpload");

            migrationBuilder.DropTable(
                name: "SaleHeaderUpload");

            migrationBuilder.DropTable(
                name: "SalePaymentUpload");

            migrationBuilder.DropTable(
                name: "TefTransactionUpload");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "StockLocation");

            migrationBuilder.DropTable(
                name: "Brand");

            migrationBuilder.DropTable(
                name: "CST");

            migrationBuilder.DropTable(
                name: "Cest");

            migrationBuilder.DropTable(
                name: "ImpostoFederal");

            migrationBuilder.DropTable(
                name: "NCM");

            migrationBuilder.DropTable(
                name: "ProductUnit");

            migrationBuilder.DropTable(
                name: "Similar");

            migrationBuilder.DropTable(
                name: "Subgroup");

            migrationBuilder.DropTable(
                name: "TaxClassification");

            migrationBuilder.DropTable(
                name: "Tributacao");

            migrationBuilder.DropTable(
                name: "Store");

            migrationBuilder.DropTable(
                name: "TabelaBPisCofins");

            migrationBuilder.DropTable(
                name: "Group");

            migrationBuilder.DropTable(
                name: "Cfop");

            migrationBuilder.DropTable(
                name: "TableA");

            migrationBuilder.DropTable(
                name: "TableB");

            migrationBuilder.DropTable(
                name: "Section");
        }
    }
}
