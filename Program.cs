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

builder.Services.AddControllers();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddScoped<IService<ClientDTO>, ClientService>();
builder.Services.AddScoped<IClientViewModel, ClientViewModel>();
builder.Services.AddDbContextFactory<ApiContext>(options => options.UseNpgsql(connectionString,  o => o.SetPostgresVersion(18, 0)));

var app = builder.Build();

// --- Application Warm-up ---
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

app.Run();
