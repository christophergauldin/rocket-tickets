using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.EntityFrameworkCore;
using RocketTickets.Data;

var builder = WebApplication.CreateBuilder(args);

// Connect to Azure Key Vault
var keyVaultUri = new Uri(
    "https://rocketticketskv12345.vault.azure.net/");

builder.Configuration.AddAzureKeyVault(
    keyVaultUri,
    new DefaultAzureCredential());

// Configure Application Insights monitoring
builder.Services.AddOpenTelemetry()
    .UseAzureMonitor();

// Configure MVC
builder.Services.AddControllersWithViews();

// Configure Azure SQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration["DatabaseConnectionString"],
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tickets}/{action=Index}/{id?}");

app.Run();