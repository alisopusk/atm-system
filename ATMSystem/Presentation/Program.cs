using Application.Extensions;
using Application.Services;
using DataAccess.InMemory.Extensions;
using DataAccess.Postgres.Extensions;
using DataAccess.Postgres.Helpers;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

long adminPassword = builder.Configuration.GetValue<long>("AdminConfig:AdminPassword");
var adminConfig = new AdminConfig(adminPassword);

builder.Services.AddApplication(adminConfig);
string? connectionString = builder.Configuration.GetConnectionString("Postgres");

if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddPostgresDataAccess(connectionString);
}
else
{
    builder.Services.AddInMemoryDataAccess();
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
WebApplication app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

if (!string.IsNullOrEmpty(connectionString))
{
    DatabaseHelper.MigrateDatabase(connectionString);
}

app.MapControllers();
app.Run();