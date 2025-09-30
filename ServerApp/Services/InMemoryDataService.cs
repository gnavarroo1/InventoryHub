using ServerApp.Models;
using ServerApp.Models.DTOs;

namespace ServerApp.Services;

/// <summary>
/// Implementación en memoria del servicio de datos
/// </summary>
public class InMemoryDataService : IDataService
{
    private readonly List<Category> _categories;
    private readonly List<Product> _products;
    private int _nextCategoryId = 4;
    private int _nextProductId = 11;

    public InMemoryDataService()
    {
        // Inicializar categorías
        _categories = new List<Category>
        {
            new() { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories" },
            new() { Id = 2, Name = "Furniture", Description = "Office and home furniture" },
            new() { Id = 3, Name = "Lighting", Description = "Lighting solutions and accessories" }
        };

        // Inicializar productos
        _products = new List<Product>
        {
            new() { Id = 1, Name = "Laptop Gaming ASUS ROG", Price = 1299.99m, Stock = 25, CategoryId = 1, Sku = "ASUS-ROG-001", MinimumStock = 5 },
            new() { Id = 2, Name = "Mechanical Keyboard RGB", Price = 149.99m, Stock = 50, CategoryId = 1, Sku = "KB-RGB-002", MinimumStock = 10 },
            new() { Id = 3, Name = "Wireless Gaming Mouse", Price = 79.99m, Stock = 75, CategoryId = 1, Sku = "MOUSE-WL-003", MinimumStock = 15 },
            new() { Id = 4, Name = "4K Monitor 27 inch", Price = 399.99m, Stock = 15, CategoryId = 1, Sku = "MON-4K-004", MinimumStock = 5 },
            new() { Id = 5, Name = "Office Chair Ergonomic", Price = 299.99m, Stock = 30, CategoryId = 2, Sku = "CHAIR-ERG-005", MinimumStock = 8 },
            new() { Id = 6, Name = "Standing Desk Adjustable", Price = 449.99m, Stock = 12, CategoryId = 2, Sku = "DESK-ADJ-006", MinimumStock = 5 },
            new() { Id = 7, Name = "Bluetooth Headphones", Price = 199.99m, Stock = 40, CategoryId = 1, Sku = "HP-BT-007", MinimumStock = 12 },
            new() { Id = 8, Name = "USB-C Hub Multiport", Price = 59.99m, Stock = 60, CategoryId = 1, Sku = "HUB-USBC-008", MinimumStock = 20 },
            new() { Id = 9, Name = "Desk Lamp LED", Price = 89.99m, Stock = 35, CategoryId = 3, Sku = "LAMP-LED-009", MinimumStock = 10 },
            new() { Id = 10, Name = "Webcam HD 1080p", Price = 129.99m, Stock = 20, CategoryId = 1, Sku = "CAM-HD-010", MinimumStock = 8 }
        };
    }

    // Métodos para productos
    public async Task<IEnumerable<ProductDto>> GetProductsAsync()
    {
        await Task.Delay(50); // Simular latencia
        
        return _products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            Category = MapCategoryToDto(_categories.First(c => c.Id == p.CategoryId)),
            Sku = p.Sku,
            IsActive = p.IsActive,
            MinimumStock = p.MinimumStock,
            IsLowStock = p.IsLowStock,
            IsOutOfStock = p.IsOutOfStock,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        await Task.Delay(25);
        
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return null;

        var category = _categories.First(c => c.Id == product.CategoryId);
        
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = MapCategoryToDto(category),
            Sku = product.Sku,
            IsActive = product.IsActive,
            MinimumStock = product.MinimumStock,
            IsLowStock = product.IsLowStock,
            IsOutOfStock = product.IsOutOfStock,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        await Task.Delay(25);
        
        var product = new Product
        {
            Id = _nextProductId++,
            Name = createProductDto.Name,
            Description = createProductDto.Description,
            Price = createProductDto.Price,
            Stock = createProductDto.Stock,
            CategoryId = createProductDto.CategoryId,
            Sku = createProductDto.Sku,
            MinimumStock = createProductDto.MinimumStock
        };

        _products.Add(product);
        
        var category = _categories.First(c => c.Id == product.CategoryId);
        
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = MapCategoryToDto(category),
            Sku = product.Sku,
            IsActive = product.IsActive,
            MinimumStock = product.MinimumStock,
            IsLowStock = product.IsLowStock,
            IsOutOfStock = product.IsOutOfStock,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        await Task.Delay(25);
        
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return null;

        if (updateProductDto.Name != null) product.Name = updateProductDto.Name;
        if (updateProductDto.Description != null) product.Description = updateProductDto.Description;
        if (updateProductDto.Price.HasValue) product.Price = updateProductDto.Price.Value;
        if (updateProductDto.Stock.HasValue) product.Stock = updateProductDto.Stock.Value;
        if (updateProductDto.CategoryId.HasValue) product.CategoryId = updateProductDto.CategoryId.Value;
        if (updateProductDto.Sku != null) product.Sku = updateProductDto.Sku;
        if (updateProductDto.IsActive.HasValue) product.IsActive = updateProductDto.IsActive.Value;
        if (updateProductDto.MinimumStock.HasValue) product.MinimumStock = updateProductDto.MinimumStock.Value;
        
        product.UpdatedAt = DateTime.UtcNow;

        var category = _categories.First(c => c.Id == product.CategoryId);
        
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = MapCategoryToDto(category),
            Sku = product.Sku,
            IsActive = product.IsActive,
            MinimumStock = product.MinimumStock,
            IsLowStock = product.IsLowStock,
            IsOutOfStock = product.IsOutOfStock,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        await Task.Delay(25);
        
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return false;

        _products.Remove(product);
        return true;
    }

    // Métodos para categorías
    public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
    {
        await Task.Delay(25);
        
        return _categories.Select(MapCategoryToDto);
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        await Task.Delay(25);
        
        var category = _categories.FirstOrDefault(c => c.Id == id);
        return category != null ? MapCategoryToDto(category) : null;
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        await Task.Delay(25);
        
        var category = new Category
        {
            Id = _nextCategoryId++,
            Name = createCategoryDto.Name,
            Description = createCategoryDto.Description
        };

        _categories.Add(category);
        
        return MapCategoryToDto(category);
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
    {
        await Task.Delay(25);
        
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return null;

        if (updateCategoryDto.Name != null) category.Name = updateCategoryDto.Name;
        if (updateCategoryDto.Description != null) category.Description = updateCategoryDto.Description;
        if (updateCategoryDto.IsActive.HasValue) category.IsActive = updateCategoryDto.IsActive.Value;
        
        category.UpdatedAt = DateTime.UtcNow;

        return MapCategoryToDto(category);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        await Task.Delay(25);
        
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null) return false;

        // Verificar si hay productos usando esta categoría
        if (_products.Any(p => p.CategoryId == id))
        {
            return false; // No permitir eliminar categorías con productos
        }

        _categories.Remove(category);
        return true;
    }

    public async Task<object> GetInventoryStatsAsync()
    {
        await Task.Delay(50);
        
        var totalProducts = _products.Count;
        var totalStock = _products.Sum(p => p.Stock);
        var lowStockProducts = _products.Count(p => p.IsLowStock);
        var outOfStockProducts = _products.Count(p => p.IsOutOfStock);
        var totalValue = _products.Sum(p => p.Price * p.Stock);

        return new
        {
            TotalProducts = totalProducts,
            TotalStock = totalStock,
            LowStockProducts = lowStockProducts,
            OutOfStockProducts = outOfStockProducts,
            TotalValue = totalValue,
            Categories = _categories.Count
        };
    }

    private static CategoryDto MapCategoryToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}