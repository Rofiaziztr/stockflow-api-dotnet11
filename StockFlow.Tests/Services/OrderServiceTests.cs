using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using StockFlow.Api.Data;
using StockFlow.Api.Factories;
using StockFlow.Api.Models;
using StockFlow.Api.Repositories;
using StockFlow.Api.Services;

namespace StockFlow.Tests.Services;

[TestFixture]
public class OrderServiceTests
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;
    private Mock<IProductRepository> _mockProductRepo = null!;
    private OrderService _orderService = null!;

    [SetUp]
    public void Setup()
    {
        // Buat database SQLite in-memory agar mendukung BeginTransactionAsync()
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _mockProductRepo = new Mock<IProductRepository>();
        var discountFactory = new DiscountFactory();
        var metricsTracker = new SystemMetricsTracker();

        _orderService = new OrderService(_context, _mockProductRepo.Object, discountFactory, metricsTracker);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Test]
    public async Task CreateOrderAsync_WhenStockIsSufficient_DeductsStockAndCreatesOrder()
    {
        // Arrange: Siapkan produk simulasi di in-memory DB
        var product = new Product
        {
            Id = 1,
            Sku = "SKU-TEST-01",
            Name = "Switch Gigabit",
            Price = 500_000m,
            Stock = 10,
            MinStockLevel = 2
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        // Act: Pelanggan VIP beli 4 unit (diskon 10% dari 2.000.000 = 1.800.000)
        var order = await _orderService.CreateOrderAsync(1, "VIP", 4);

        // Assert
        Assert.That(order.TotalPrice, Is.EqualTo(1_800_000m));
        Assert.That(product.Stock, Is.EqualTo(6));
        Assert.That(await _context.StockLogs.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public void CreateOrderAsync_WhenStockIsInsufficient_ThrowsInvalidOperationException()
    {
        // Arrange: Stok hanya tersedia 2 unit
        var product = new Product { Id = 1, Sku = "SKU-TEST-02", Name = "Kabel LAN", Price = 50_000m, Stock = 2 };
        _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        // Act & Assert: Minta 5 unit -> wajib ditolak
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _orderService.CreateOrderAsync(1, "Regular", 5));

        Assert.That(ex!.Message, Does.Contain("Stok tidak mencukupi"));
    }
}