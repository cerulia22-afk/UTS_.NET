using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UTS_IF133_1003240046.Data;
using UTS_IF133_1003240046.Dtos;
using UTS_IF133_1003240046.Models;

namespace UTS_IF133_1003240046.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Produk tidak ditemukan",
                Detail = $"Produk dengan id {id} tidak ditemukan.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductDto dto)
    {
        var codeExists = await _context.Products
            .AnyAsync(p => p.Code == dto.Code);

        if (codeExists)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Code produk duplikat",
                Detail = $"Produk dengan code '{dto.Code}' sudah terdaftar.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var product = new Product
        {
            Code = dto.Code.Trim(),
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            IsActive = dto.IsActive
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Produk baru dibuat: {ProductId} ({Code})", product.Id, product.Code);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Produk tidak ditemukan",
                Detail = $"Produk dengan id {id} tidak ditemukan.",
                Status = StatusCodes.Status404NotFound
            });
        }

        var duplicateCode = await _context.Products
            .AnyAsync(p => p.Code == dto.Code && p.Id != id);

        if (duplicateCode)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Code produk duplikat",
                Detail = $"Produk dengan code '{dto.Code}' sudah digunakan oleh produk lain.",
                Status = StatusCodes.Status409Conflict
            });
        }

        product.Code = dto.Code.Trim();
        product.Name = dto.Name.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Produk diperbarui: {ProductId} ({Code})", product.Id, product.Code);

        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Produk tidak ditemukan",
                Detail = $"Produk dengan id {id} tidak ditemukan.",
                Status = StatusCodes.Status404NotFound
            });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Produk dihapus: {ProductId} ({Code})", product.Id, product.Code);

        return NoContent();
    }
}
