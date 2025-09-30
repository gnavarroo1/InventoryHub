namespace ServerApp.Models;

/// <summary>
/// Representa un producto en el sistema de inventario
/// </summary>
public class Product
{
    /// <summary>
    /// Identificador único del producto
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada del producto
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Precio del producto
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Cantidad disponible en stock
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Identificador de la categoría a la que pertenece
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Categoría del producto (navegación)
    /// </summary>
    public Category? Category { get; set; }

    /// <summary>
    /// SKU (Stock Keeping Unit) del producto
    /// </summary>
    public string? Sku { get; set; }

    /// <summary>
    /// Indica si el producto está activo
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Stock mínimo antes de considerar el producto como bajo en inventario
    /// </summary>
    public int MinimumStock { get; set; } = 10;

    /// <summary>
    /// Fecha de creación del producto
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de última modificación
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Indica si el producto tiene stock bajo
    /// </summary>
    public bool IsLowStock => Stock <= MinimumStock;

    /// <summary>
    /// Indica si el producto está agotado
    /// </summary>
    public bool IsOutOfStock => Stock <= 0;
}