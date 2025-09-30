namespace ServerApp.Models.DTOs;

/// <summary>
/// DTO para transferencia de datos de productos
/// </summary>
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public CategoryDto Category { get; set; } = new();
    public string? Sku { get; set; }
    public bool IsActive { get; set; }
    public int MinimumStock { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsOutOfStock { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// DTO para creación de productos
/// </summary>
public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public string? Sku { get; set; }
    public int MinimumStock { get; set; } = 10;
}

/// <summary>
/// DTO para actualización de productos
/// </summary>
public class UpdateProductDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public int? CategoryId { get; set; }
    public string? Sku { get; set; }
    public bool? IsActive { get; set; }
    public int? MinimumStock { get; set; }
}