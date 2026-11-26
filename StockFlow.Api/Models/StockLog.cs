using System.ComponentModel.DataAnnotations;

namespace StockFlow.Api.Models;

public class StockLog
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required]
    [MaxLength(10)]
    public string ChangeType { get; set; } = string.Empty; // "IN" atau "OUT"

    public int QuantityChanged { get; set; }

    [MaxLength(255)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}