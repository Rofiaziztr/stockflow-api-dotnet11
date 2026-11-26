using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.DTOs;
using StockFlow.Api.Services;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly SystemMetricsTracker _metricsTracker;

    public OrdersController(IOrderService orderService, SystemMetricsTracker metricsTracker)
    {
        _orderService = orderService;
        _metricsTracker = metricsTracker;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("metrics")]
    public IActionResult GetSessionMetrics()
    {
        return Ok(_metricsTracker.GetStats());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(dto.ProductId, dto.CustomerType, dto.Quantity);
            return CreatedAtAction(nameof(GetAll), new { id = order.Id }, new
            {
                order.Id,
                order.ProductId,
                order.CustomerType,
                order.Quantity,
                order.TotalPrice,
                order.OrderDate,
                Status = "Completed"
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}