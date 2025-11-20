using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Writers;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<TenantSetting>(builder.Configuration.GetSection(nameof(TenantSetting)));
builder.Services.AddSingleton<TenantSetting>();
TenantSetting options = new();
builder.Configuration.GetSection(nameof(TenantSetting)).Bind(options);
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
var defaultDbProvider = options.Default.DBprovider;
if(defaultDbProvider.ToLower() == "mssql")
{
    builder.Services.AddDbContext<ApplicationDbContext>(m => m.UseSqlServer(options.Default.ConnectionString));
}
foreach (var tenant in options.Tenants)
{
    var connectionString = tenant.ConnectionString ?? options.Default.ConnectionString;
    using var dbContext = builder.Services.BuildServiceProvider().GetRequiredService<ApplicationDbContext>();
    dbContext.Database.SetConnectionString(connectionString);
    if (dbContext.Database.GetPendingMigrations().Any())
    {
        dbContext.Database.Migrate();
    }
}
builder.Services.AddScoped<TenantService, TenantService>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run(); 
