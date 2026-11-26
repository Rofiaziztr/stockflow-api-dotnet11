using System.ComponentModel.DataAnnotations;

namespace StockFlow.Api.DTOs;

public class CreateOrderDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(20)]
    public string CustomerType { get; set; } = "Regular"; // Regular, VIP, Wholesale

    [Range(1, int.MaxValue, ErrorMessage = "Jumlah pesanan minimal 1.")]
    public int Quantity { get; set; }
}