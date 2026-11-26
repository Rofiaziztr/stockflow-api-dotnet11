using StockFlow.Api.Models;

namespace StockFlow.Api.Services;

public interface IProductService
{
    Task<Product> RestockProductAsync(int productId, int quantityAdded, string notes);
}