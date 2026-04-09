using IraqWholesale.API.Repositories;
using IraqWholesale.Application.Repositories;
using IraqWholesale.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register DbContext with PostgreSQL
// Connection string should be stored in appsettings.json or environment variables
builder.Services.AddDbContext<WholesaleDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Add controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI for development
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Iraq Wholesale Marketplace API",
            Version = "v1",
            Description = "B2B wholesale marketplace API for the Iraqi market (Al Qurnah, Basra region)"
        });
    });
}

// Configure CORS for Flutter mobile app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFlutterApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use HTTPS redirection in production
// app.UseHttpsRedirection();

// Use CORS policy
app.UseCors("AllowFlutterApp");

// Enable authorization if needed in future
// app.UseAuthorization();

// Map controllers
app.MapControllers();

// Health check endpoint for monitoring
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

try
{
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Application startup failed: {ex.Message}");
    throw;
}
