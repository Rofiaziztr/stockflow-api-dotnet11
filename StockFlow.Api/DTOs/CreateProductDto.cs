using System.ComponentModel.DataAnnotations;

namespace StockFlow.Api.DTOs;

public class CreateProductDto
{
    [Required]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Harga harus lebih dari 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int InitialStock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinStockLevel { get; set; }
}

public class RestockDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Jumlah restock minimal 1.")]
    public int Quantity { get; set; }

    [MaxLength(255)]
    public string Notes { get; set; } = string.Empty;
}