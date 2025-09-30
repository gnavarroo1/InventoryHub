namespace ServerApp.Models;

/// <summary>
/// Representa una categoría de productos en el sistema de inventario
/// </summary>
public class Category
{
    /// <summary>
    /// Identificador único de la categoría
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre de la categoría
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción opcional de la categoría
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indica si la categoría está activa
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Fecha de creación de la categoría
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha de última modificación
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}