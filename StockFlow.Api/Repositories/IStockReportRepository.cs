using StockFlow.Api.Models;

namespace StockFlow.Api.Repositories;

public interface IStockReportRepository
{
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
}