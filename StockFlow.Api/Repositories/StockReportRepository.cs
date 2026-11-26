using Microsoft.Data.SqlClient;
using StockFlow.Api.Models;

namespace StockFlow.Api.Repositories;

public class StockReportRepository : IStockReportRepository
{
    private readonly string _connectionString;

    public StockReportRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' tidak ditemukan.");
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        var lowStockProducts = new List<Product>();

        const string query = @"
            SELECT Id, Sku, Name, Price, Stock, MinStockLevel 
            FROM Products 
            WHERE Stock <= MinStockLevel 
            ORDER BY Stock ASC";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lowStockProducts.Add(new Product
            {
                Id = reader.GetInt32(0),
                Sku = reader.GetString(1),
                Name = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                MinStockLevel = reader.GetInt32(5)
            });
        }

        return lowStockProducts;
    }
}