using OpenSale.ERP.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using OpenSale.ERP;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using OpenSale.ERP.Components.Account;
using System.Diagnostics;
using OpenSale.ERP.Services.Seeding;
using OpenSale.ERP.Services;
using OpenSale.ERP.Interfaces;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddFluentUIComponents();

var connectionString = builder.Configuration.GetConnectionString("ApiContext");

// Registers IDbContextFactory<ApiContext> (singleton) and ApiContext (scoped, used by Identity).
builder.Services.AddDbContextFactory<ApiContext>(options => options.UseNpgsql(connectionString));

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

builder.Services.AddScoped<IService<City, CityDto, CityOptional>, CityService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var timer = new Stopwatch();
    timer.Start();
    var services = scope.ServiceProvider;
    try
    {
        var dbContextFactory = services.GetRequiredService<IDbContextFactory<ApiContext>>();

        if (await SeedService.SeedingStateAndCities(dbContextFactory) is false)
        {
            timer.Stop();
            Console.WriteLine($"Database seed failed and was rolled back, took {timer.ElapsedMilliseconds} ms.");
        }

        timer.Stop();
        Console.WriteLine($"Database context has been successfully warmed up, took {timer.ElapsedMilliseconds} ms.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while warming up the database context (rolled back): {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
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

app.Run();
