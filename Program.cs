global using LanguageExt;
global using static LanguageExt.Prelude;
using OpenSale.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Context;
using Microsoft.EntityFrameworkCore;
using OpenSale.Services;
using OpenSale.DTO;
using OpenSale.ViewModel;
using OpenSale.Model;
using System.Diagnostics;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using OpenSale.Components.Account;
using Microsoft.Extensions.DependencyInjection;
using OpenSale.Components.Pages.Encarte;
using Coravel;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApiContext");
Console.WriteLine(connectionString);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddFluentUIComponents();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo { Title = "MyAPI", Version = "v1" });
});
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

//services Coravel
builder.Services.AddScheduler();
builder.Services.AddTransient<EncarteInvocable>();

builder.Services.AddSingleton<FileProcessingQueue>();
builder.Services.AddHostedService<ProcessNCMsFileService>();
// services
builder.Services.AddScoped<IService<ClientDTO>, ClientService>();
builder.Services.AddScoped<IService<SupplierDTO>, SupplierService>();
builder.Services.AddScoped<IService<StoreDTO>, StoreService>();
builder.Services.AddScoped<IService<SectionDTO>, SectionService>();
builder.Services.AddScoped<IService<GroupDTO>, GroupService>();
builder.Services.AddScoped<IService<SubgroupDTO>, SubgroupService>();
builder.Services.AddScoped<IService<MarketingDTO>, MarketingService>();
builder.Services.AddScoped<IService<BrandDTO>, BrandService>();
builder.Services.AddScoped<IService<NcmDTO>, NCMService>();
builder.Services.AddScoped<IService<CESTDTO>, CESTService>();
builder.Services.AddScoped<IService<TaxClassificationDTO>, TaxClassificationService>();
builder.Services.AddScoped<IService<CSTDTO>, CSTService>();
builder.Services.AddScoped<IService<ProductDTO>, ProductService>();
builder.Services.AddScoped<IService<ProductUnitDTO>, ProductUnitService>();
builder.Services.AddScoped<IService<TableADTO>, TableAService>();
builder.Services.AddScoped<IService<TableBDTO>, TableBService>();
builder.Services.AddScoped<IService<ProductPriceDTO>, ProductPriceService>();
builder.Services.AddScoped<IService<ProductSupplierDTO>, ProductSupplierService>();
builder.Services.AddScoped<IService<CityDTO>, CityService>();
builder.Services.AddScoped<IService<StockLocationDTO>, StockService>();
builder.Services.AddScoped<IProductBatchAlteringService, ProductBatchAlteringService>();
builder.Services.AddScoped<IService<StockFlowsDTO>, StockFlowsService>();
builder.Services.AddScoped<IService<StockRequestDTO>, StockRequestService>();
builder.Services.AddScoped<IService<SimilarDTO>, SimilarService>();
builder.Services.AddScoped<IService<EncarteDTO>, EncarteService>();
builder.Services.AddScoped<IService<AccountChartRegisterDTO>, AccountChartRegisterService>();
builder.Services.AddScoped<IService<CurrentAccountDTO>, CurrentAccountService>();
builder.Services.AddScoped<IService<BankDTO>, BankService>();
builder.Services.AddScoped<IService<DebtDTO>, DebtService>();
builder.Services.AddScoped<IService<PaymentDTO>, PaymentService>();
builder.Services.AddScoped<IDebtLiquidationService, DebtLiquidationService>();
builder.Services.AddScoped<IPaymentLiquidationService, PaymentLiquidationService>();
builder.Services.AddScoped<IService<PaymentOptionsDTO>, PaymentOptionsService>();
builder.Services.AddScoped<IService<SubsystemDTO>, SubsystemService>();
builder.Services.AddScoped<IService<CfopDTO>, CfopService>();
builder.Services.AddScoped<IService<TributacaoDTO>, TributacaoService>();
builder.Services.AddScoped<IService<ImpostoFederalDTO>, ImpostoFederalService>();
builder.Services.AddScoped<IService<TabelaBPisCofinsDTO>, TabelaBPisCofinsService>();

builder.Services.AddScoped<ISubsystemAuthService, SubsystemAuthService>();
// identity services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();

// view models
builder.Services.AddScoped<ICSTViewModel, CSTViewModel>();
builder.Services.AddScoped<IViewModel<ProductDTO>, ProductViewModel>();
builder.Services.AddScoped<ProductViewModel, ProductViewModel>();
builder.Services.AddScoped<IProductUnitViewModel, ProductUnitViewModel>();
builder.Services.AddScoped<IMarketingViewModel, MarketingViewModel>();
builder.Services.AddScoped<IProductBatchAlteringViewModel, ProductBatchAlteringViewModel>();
builder.Services.AddScoped<IViewModel<ClientDTO>, ClientViewModel>();
builder.Services.AddScoped<IViewModel<SupplierDTO>, SupplierViewModel>();
builder.Services.AddScoped<IViewModel<StoreDTO>, StoreViewModel>();
builder.Services.AddScoped<IViewModel<BrandDTO>, BrandViewModel>();
builder.Services.AddScoped<IViewModel<NcmDTO>, NCMViewModel>();
builder.Services.AddScoped<IViewModel<CESTDTO>, CESTViewModel>();
builder.Services.AddScoped<IViewModel<TaxClassificationDTO>, TaxClassificationViewModel>();
builder.Services.AddScoped<IViewModel<TableADTO>, TableAViewModel>();
builder.Services.AddScoped<IViewModel<TableBDTO>, TableBViewModel>();
builder.Services.AddScoped<IViewModel<ProductPriceDTO>, ProductPriceViewModel>();
builder.Services.AddScoped<IViewModel<CityDTO>, CityViewModel>();
builder.Services.AddScoped<IViewModel<ProductSupplierDTO>, ProductSupplierViewModel>();
builder.Services.AddScoped<IViewModel<SectionDTO>, SectionViewModel>();
builder.Services.AddScoped<IViewModel<GroupDTO>, GroupViewModel>();
builder.Services.AddScoped<IViewModel<SubgroupDTO>, SubgroupViewModel>();
builder.Services.AddScoped<IViewModel<StockLocationDTO>, StockViewModel>();
builder.Services.AddScoped<IViewModel<StockFlowsDTO>, StockFlowsViewModel>();
builder.Services.AddScoped<IViewModel<StockRequestDTO>, StockRequestViewModel>();
builder.Services.AddScoped<IViewModel<SimilarDTO>, SimilarViewModel>();
builder.Services.AddScoped<IViewModel<EncarteDTO>, EncarteViewModel>();
builder.Services.AddScoped<IViewModel<AccountChartRegisterDTO>, AccountChartRegisterViewModel>();
builder.Services.AddScoped<IViewModel<CurrentAccountDTO>, CurrentAccountViewModel>();
builder.Services.AddScoped<IViewModel<BankDTO>, BankViewModel>();
builder.Services.AddScoped<IViewModel<DebtDTO>, DebtViewModel>();
builder.Services.AddScoped<IViewModel<PaymentDTO>, PaymentViewModel>();
builder.Services.AddScoped<IViewModel<PaymentOptionsDTO>, PaymentOptionsViewModel>();
builder.Services.AddScoped<IViewModel<PaymentTypeDTO>, PaymentTypeViewModel>();
builder.Services.AddScoped<IViewModel<SubsystemDTO>, SubsystemsViewModel>();

// identity view models
builder.Services.AddScoped<IUserViewModel, UserViewModel>();
builder.Services.AddScoped<IRoleViewModel, RoleViewModel>();


builder.Services.AddDbContextFactory<ApiContext>(options => {
        options.UseNpgsql(connectionString, o => o.SetPostgresVersion(18, 0));    
        #if DEBUG
        options.EnableSensitiveDataLogging();
        #endif
    }
);

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityRedirectManager>();

builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddIdentityCore<User>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApiContext>()
    .AddSignInManager()
    .AddRoleManager<RoleManager<IdentityRole>>()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<User>, IdentityNoOpEmailSender>();

var app = builder.Build();
app.Services.UseScheduler(sch => sch.Schedule<EncarteInvocable>().DailyAtHour(0).RunOnceAtStart());
app.UseSwagger();
app.UseSwaggerUI();

Console.WriteLine("Application is starting, beginning warm-up...");

using (var scope = app.Services.CreateScope())
{
    var timer = new Stopwatch();
    timer.Start();
    var services = scope.ServiceProvider;
    try
    {
        var dbContextFactory = services.GetRequiredService<IDbContextFactory<ApiContext>>();
        await using var dbContext = await dbContextFactory.CreateDbContextAsync();
        await dbContext.Database.CanConnectAsync();

        await Seed.InitializeStateFromCsvAsync(dbContext);
        await Seed.InitializeCityFromCsvAsync(dbContext);
        await Seed.InitializeTablesFromCsvAsync(dbContext);
        await Seed.InitializeBanksFromCsv(dbContext);
        await Seed.InitializePaymentMethods(dbContext);
        await Seed.InitializeCFOP(dbContext);
        await Seed.InitializeDefaultUserAsync(services);

        timer.Stop();
        Console.WriteLine($"Database context has been successfully warmed up, took {timer.ElapsedMilliseconds} ms.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while warming up the database context: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllers();

app.MapAdditionalIdentityEndpoints();

app.Run();