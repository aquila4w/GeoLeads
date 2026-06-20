using GeoLeads.API.Services;
using GeoLeads.Data.Context;
using Microsoft.EntityFrameworkCore;

const string corsPolicy = "CorsPolicy";

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// CORS allow-list so the SPA (served from a different origin) can call the API.
// Origins come from configuration (Cors:AllowedOrigins); add production origins on deploy.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
    });
});

var connectionString = builder.Configuration.GetConnectionString("GeoLeadsDB")
    ?? throw new InvalidOperationException("Connection string 'GeoLeadsDB' not found.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors(corsPolicy);
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.InitializeAsync(db);
}

app.Run();

// Exposed so WebApplicationFactory<Program> can bootstrap the API in integration tests.
public partial class Program;
