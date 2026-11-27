using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Data;
using StockFlow.Api.Factories;
using StockFlow.Api.Repositories;
using StockFlow.Api.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
.AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });;
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS agar React SPA (port 5173) diizinkan mengakses API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Database Context (EF Core + SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories (Scoped per HTTP Request)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IStockReportRepository, StockReportRepository>();

// Factories & Services
builder.Services.AddScoped<IDiscountFactory, DiscountFactory>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Singleton Pattern (1 instance untuk seluruh siklus hidup aplikasi)
builder.Services.AddSingleton<SystemMetricsTracker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();