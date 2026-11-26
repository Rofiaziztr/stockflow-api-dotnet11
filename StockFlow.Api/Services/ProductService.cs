using StockFlow.Api.Data;
using StockFlow.Api.Models;
using StockFlow.Api.Repositories;

namespace StockFlow.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly IProductRepository _productRepository;

    public ProductService(AppDbContext context, IProductRepository productRepository)
    {
        _context = context;
        _productRepository = productRepository;
    }

    public async Task<Product> RestockProductAsync(int productId, int quantityAdded, string notes)
    {
        if (quantityAdded <= 0)
            throw new ArgumentException("Jumlah restock harus lebih dari 0.");

        var product = await _productRepository.GetByIdAsync(productId)
            ?? throw new KeyNotFoundException($"Produk dengan ID {productId} tidak ditemukan.");

        product.Stock += quantityAdded;

        var stockLog = new StockLog
        {
            ProductId = product.Id,
            ChangeType = "IN",
            QuantityChanged = quantityAdded,
            Notes = string.IsNullOrWhiteSpace(notes) ? "Restock barang masuk" : notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.StockLogs.Add(stockLog);
        await _context.SaveChangesAsync();

        return product;
    }
}