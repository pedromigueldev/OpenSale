using OpenSale.ERP.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using OpenSale.ERP;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using OpenSale.ERP.Features.Account;
using System.Diagnostics;
using OpenSale.ERP.Services.Seeding;
using OpenSale.ERP.Features;
using OpenSale.ERP.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddFluentUIComponents(config =>
{
    config.Toast.AllowDismiss = false;
    config.Toast.Position = ToastPosition.TopEnd;   
});

builder.Services.AddDbContextFactory<ApiContext>(static options => options.UseSqlite("DataSource=OpenSale.db"));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityRedirectManager>();

builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<ApiContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new OptionalJsonConverterFactory());
    });;
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddFeatures();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var timer = new Stopwatch();
    timer.Start();
    var services = scope.ServiceProvider;
    try
    {
        var dbContextFactory = services.GetRequiredService<IDbContextFactory<ApiContext>>();
        var results = await Task.WhenAll(
            SeedService.SeedingBanks(dbContextFactory),
            SeedService.SeedingIcmsOrigin(dbContextFactory),
            SeedService.SeedingIcmsCst(dbContextFactory),
            SeedService.SeedingStateAndCities(dbContextFactory),
            SeedService.SeedingCfops(dbContextFactory),
            SeedService.SeedingPisCofinsCsts(dbContextFactory)
        );
        timer.Stop();

        if (results.Any(static e => e.Count > 0)) {
            results.ToList().ForEach(static Err => Err.ForEach(Console.WriteLine));
            return;
        }

        timer.Stop();
        Console.WriteLine($"Database context has been successfully warmed up, took {timer.ElapsedMilliseconds} ms.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while warming up the database context (rolled back): {ex.Message}");
        return;
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.MapControllers();

app.Run();
