using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.DTOs;
using StockFlow.Api.Models;
using StockFlow.Api.Repositories;
using StockFlow.Api.Services;

namespace StockFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly IProductService _productService;
    private readonly IStockReportRepository _reportRepository;

    public ProductsController(
        IProductRepository productRepository,
        IProductService productService,
        IStockReportRepository reportRepository)
    {
        _productRepository = productRepository;
        _productService = productService;
        _reportRepository = reportRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _productRepository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan." });

        return Ok(product);
    }

    // Endpoint ADO.NET Raw SQL untuk Low-Stock Alert
    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<Product>>> GetLowStockAlert()
    {
        var lowStockItems = await _reportRepository.GetLowStockProductsAsync();
        return Ok(lowStockItems);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductDto dto)
    {
        var existing = await _productRepository.GetBySkuAsync(dto.Sku);
        if (existing is not null)
            return BadRequest(new { message = $"SKU '{dto.Sku}' sudah terdaftar." });

        var product = new Product
        {
            Sku = dto.Sku,
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.InitialStock,
            MinStockLevel = dto.MinStockLevel
        };

        var created = await _productRepository.AddAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:int}/restock")]
    public async Task<ActionResult<Product>> Restock(int id, [FromBody] RestockDto dto)
    {
        try
        {
            var updatedProduct = await _productService.RestockProductAsync(id, dto.Quantity, dto.Notes);
            return Ok(updatedProduct);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}