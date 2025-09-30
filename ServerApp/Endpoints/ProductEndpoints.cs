using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models.DTOs;
using ServerApp.Services;

namespace ServerApp.Endpoints;

/// <summary>
/// Endpoints para la gestión de productos
/// </summary>
public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        // GET /api/products - Obtener todos los productos
        group.MapGet("/", GetProducts)
            .WithName("GetProducts")
            .WithSummary("Obtiene todos los productos")
            .WithDescription("Retorna una lista de todos los productos disponibles en el inventario");

        // GET /api/products/{id} - Obtener producto por ID
        group.MapGet("/{id:int}", GetProductById)
            .WithName("GetProductById")
            .WithSummary("Obtiene un producto por ID")
            .WithDescription("Retorna los detalles de un producto específico");

        // POST /api/products - Crear nuevo producto
        group.MapPost("/", CreateProduct)
            .WithName("CreateProduct")
            .WithSummary("Crea un nuevo producto")
            .WithDescription("Crea un nuevo producto en el inventario");

        // PUT /api/products/{id} - Actualizar producto
        group.MapPut("/{id:int}", UpdateProduct)
            .WithName("UpdateProduct")
            .WithSummary("Actualiza un producto")
            .WithDescription("Actualiza los datos de un producto existente");

        // DELETE /api/products/{id} - Eliminar producto
        group.MapDelete("/{id:int}", DeleteProduct)
            .WithName("DeleteProduct")
            .WithSummary("Elimina un producto")
            .WithDescription("Elimina un producto del inventario");

        // GET /api/products/stats - Obtener estadísticas de inventario
        group.MapGet("/stats", GetInventoryStats)
            .WithName("GetInventoryStats")
            .WithSummary("Obtiene estadísticas del inventario")
            .WithDescription("Retorna estadísticas generales del inventario");

        // Endpoint legacy para compatibilidad con el frontend actual
        endpoints.MapGet("/api/productlist", GetProductsLegacy)
            .WithName("GetProductsLegacy")
            .WithSummary("Endpoint legacy para productos")
            .WithDescription("Endpoint de compatibilidad para el frontend actual");
    }

    private static async Task<IResult> GetProducts(
        IDataService dataService,
        IMemoryCache cache)
    {
        const string cacheKey = "products_list_v2";
        
        if (!cache.TryGetValue(cacheKey, out var cachedProducts))
        {
            var products = await dataService.GetProductsAsync();
            
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.Normal
            };
            
            cache.Set(cacheKey, products, cacheOptions);
            cachedProducts = products;
        }

        return Results.Ok(cachedProducts);
    }

    private static async Task<IResult> GetProductById(
        int id,
        IDataService dataService)
    {
        var product = await dataService.GetProductByIdAsync(id);
        
        return product != null 
            ? Results.Ok(product) 
            : Results.NotFound($"Producto con ID {id} no encontrado");
    }

    private static async Task<IResult> CreateProduct(
        CreateProductDto createProductDto,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var product = await dataService.CreateProductAsync(createProductDto);
            
            // Invalidar caché
            cache.Remove("products_list_v2");
            cache.Remove("products_list");
            cache.Remove("inventory_stats");
            
            return Results.Created($"/api/products/{product.Id}", product);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al crear producto: {ex.Message}");
        }
    }

    private static async Task<IResult> UpdateProduct(
        int id,
        UpdateProductDto updateProductDto,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var product = await dataService.UpdateProductAsync(id, updateProductDto);
            
            if (product == null)
            {
                return Results.NotFound($"Producto con ID {id} no encontrado");
            }
            
            // Invalidar caché
            cache.Remove("products_list_v2");
            cache.Remove("products_list");
            cache.Remove("inventory_stats");
            
            return Results.Ok(product);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al actualizar producto: {ex.Message}");
        }
    }

    private static async Task<IResult> DeleteProduct(
        int id,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var deleted = await dataService.DeleteProductAsync(id);
            
            if (!deleted)
            {
                return Results.NotFound($"Producto con ID {id} no encontrado");
            }
            
            // Invalidar caché
            cache.Remove("products_list_v2");
            cache.Remove("products_list");
            cache.Remove("inventory_stats");
            
            return Results.NoContent();
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al eliminar producto: {ex.Message}");
        }
    }

    private static async Task<IResult> GetInventoryStats(
        IDataService dataService,
        IMemoryCache cache)
    {
        const string cacheKey = "inventory_stats";
        
        if (!cache.TryGetValue(cacheKey, out var cachedStats))
        {
            var stats = await dataService.GetInventoryStatsAsync();
            
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3),
                SlidingExpiration = TimeSpan.FromMinutes(1),
                Priority = CacheItemPriority.High
            };
            
            cache.Set(cacheKey, stats, cacheOptions);
            cachedStats = stats;
        }

        return Results.Ok(cachedStats);
    }

    // Endpoint legacy para compatibilidad
    private static async Task<IResult> GetProductsLegacy(
        IDataService dataService,
        IMemoryCache cache)
    {
        const string cacheKey = "products_list";
        
        if (!cache.TryGetValue(cacheKey, out var cachedProducts))
        {
            var products = await dataService.GetProductsAsync();
            
            // Convertir al formato legacy esperado por el frontend actual
            var legacyProducts = products.Select(p => new
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                Category = new { Id = p.Category.Id, Name = p.Category.Name }
            });
            
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.Normal
            };
            
            cache.Set(cacheKey, legacyProducts, cacheOptions);
            cachedProducts = legacyProducts;
        }

        return Results.Ok(cachedProducts);
    }
}