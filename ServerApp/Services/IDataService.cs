using ServerApp.Models;
using ServerApp.Models.DTOs;

namespace ServerApp.Services;

/// <summary>
/// Interfaz para el servicio de datos del inventario
/// </summary>
public interface IDataService
{
    // Métodos para productos
    Task<IEnumerable<ProductDto>> GetProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
    Task<bool> DeleteProductAsync(int id);

    // Métodos para categorías
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto);
    Task<bool> DeleteCategoryAsync(int id);

    // Métodos de estadísticas
    Task<object> GetInventoryStatsAsync();
}