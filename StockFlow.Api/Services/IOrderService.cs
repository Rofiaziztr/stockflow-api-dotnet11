using StockFlow.Api.Models;

namespace StockFlow.Api.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(int productId, string customerType, int quantity);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
}