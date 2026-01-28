global using LanguageExt;
global using static LanguageExt.Prelude;
using OpenSale.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Context;
using Microsoft.EntityFrameworkCore;
using OpenSale.Services;
using OpenSale.DTO;
using OpenSale.ViewModel;
using System.Diagnostics;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApiContext");
Console.WriteLine(connectionString);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddFluentUIComponents();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo { Title = "MyAPI", Version = "v1" });
});


builder.Services.AddControllers();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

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

// view models
builder.Services.AddScoped<IClientViewModel, ClientViewModel>();
builder.Services.AddScoped<IClientEditViewModel, ClientEditViewModel>();
builder.Services.AddScoped<IClientCreateViewModel, ClientCreateViewModel>();
builder.Services.AddScoped<IViewModel<SupplierDTO>, SupplierViewModel>();
builder.Services.AddScoped<ISupplierCreateViewModel, SupplierCreateViewModel>();
builder.Services.AddScoped<ISupplierEditViewModel, SupplierEditViewModel>();
builder.Services.AddScoped<IStoreViewModel, StoreViewModel>();
builder.Services.AddScoped<IStoreCreateViewModel, StoreCreateViewModel>();
builder.Services.AddScoped<IStoreEditViewModel, StoreEditViewModel>();
builder.Services.AddScoped<IMarketingViewModel, MarketingViewModel>();
builder.Services.AddScoped<IViewModel<BrandDTO>, BrandViewModel>();
builder.Services.AddScoped<INCMViewModel, NCMViewModel>();
builder.Services.AddScoped<INCMCreateViewModel, NCMCreateViewModel>();
builder.Services.AddScoped<IViewModel<CESTDTO>, CESTViewModel>();
builder.Services.AddScoped<ITaxClassificationViewModel, TaxClassificationViewModel>();
builder.Services.AddScoped<ICSTViewModel, CSTViewModel>();
builder.Services.AddScoped<IProductViewModel, ProductViewModel>();
builder.Services.AddScoped<IProductUnitViewModel, ProductUnitViewModel>();
builder.Services.AddScoped<IViewModel<TableADTO>, TableAViewModel>();
builder.Services.AddScoped<IViewModel<TableBDTO>, TableBViewModel>();
builder.Services.AddScoped<IViewModel<ProductPriceDTO>, ProductPriceViewModel>();
builder.Services.AddScoped<IViewModel<CityDTO>,CityViewModel>();
builder.Services.AddScoped<IViewModel<ProductSupplierDTO>, ProductSupplierViewModel>();


builder.Services.AddDbContextFactory<ApiContext>(options => options.UseNpgsql(connectionString,  o => o.SetPostgresVersion(18, 0)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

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
app.Run();
