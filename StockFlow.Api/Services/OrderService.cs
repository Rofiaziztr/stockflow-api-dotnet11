using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Data;
using StockFlow.Api.Factories;
using StockFlow.Api.Models;
using StockFlow.Api.Repositories;

namespace StockFlow.Api.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IProductRepository _productRepository;
    private readonly IDiscountFactory _discountFactory;
    private readonly SystemMetricsTracker _metricsTracker;

    public OrderService(
        AppDbContext context,
        IProductRepository productRepository,
        IDiscountFactory discountFactory,
        SystemMetricsTracker metricsTracker)
    {
        _context = context;
        _productRepository = productRepository;
        _discountFactory = discountFactory;
        _metricsTracker = metricsTracker;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync() =>
        await _context.Orders
            .Include(o => o.Product)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<Order> CreateOrderAsync(int productId, string customerType, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Jumlah pesanan harus lebih dari 0.");

        var product = await _productRepository.GetByIdAsync(productId)
            ?? throw new KeyNotFoundException($"Produk dengan ID {productId} tidak ditemukan.");

        if (product.Stock < quantity)
            throw new InvalidOperationException($"Stok tidak mencukupi. Stok tersedia: {product.Stock}, diminta: {quantity}.");

        // Hitung total harga menggunakan Factory Pattern
        var discountStrategy = _discountFactory.GetStrategy(customerType);
        var rawTotal = product.Price * quantity;
        var finalTotal = discountStrategy.ApplyDiscount(rawTotal);

        // Jalankan dalam Database Transaction agar atomik
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            product.Stock -= quantity;

            var order = new Order
            {
                ProductId = product.Id,
                CustomerType = customerType,
                Quantity = quantity,
                TotalPrice = finalTotal,
                OrderDate = DateTime.UtcNow
            };

            var stockLog = new StockLog
            {
                ProductId = product.Id,
                ChangeType = "OUT",
                QuantityChanged = quantity,
                Notes = $"Order pelanggan ({customerType}) sebanyak {quantity} unit",
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            _context.StockLogs.Add(stockLog);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Update metrik pada Singleton instance
            _metricsTracker.IncrementOrdersProcessed();

            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}