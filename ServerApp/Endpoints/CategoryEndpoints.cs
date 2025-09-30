using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models.DTOs;
using ServerApp.Services;

namespace ServerApp.Endpoints;

/// <summary>
/// Endpoints para la gestión de categorías
/// </summary>
public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/categories")
            .WithTags("Categories")
            .WithOpenApi();

        // GET /api/categories - Obtener todas las categorías
        group.MapGet("/", GetCategories)
            .WithName("GetCategories")
            .WithSummary("Obtiene todas las categorías")
            .WithDescription("Retorna una lista de todas las categorías disponibles");

        // GET /api/categories/{id} - Obtener categoría por ID
        group.MapGet("/{id:int}", GetCategoryById)
            .WithName("GetCategoryById")
            .WithSummary("Obtiene una categoría por ID")
            .WithDescription("Retorna los detalles de una categoría específica");

        // POST /api/categories - Crear nueva categoría
        group.MapPost("/", CreateCategory)
            .WithName("CreateCategory")
            .WithSummary("Crea una nueva categoría")
            .WithDescription("Crea una nueva categoría en el sistema");

        // PUT /api/categories/{id} - Actualizar categoría
        group.MapPut("/{id:int}", UpdateCategory)
            .WithName("UpdateCategory")
            .WithSummary("Actualiza una categoría")
            .WithDescription("Actualiza los datos de una categoría existente");

        // DELETE /api/categories/{id} - Eliminar categoría
        group.MapDelete("/{id:int}", DeleteCategory)
            .WithName("DeleteCategory")
            .WithSummary("Elimina una categoría")
            .WithDescription("Elimina una categoría del sistema (solo si no tiene productos asociados)");
    }

    private static async Task<IResult> GetCategories(
        IDataService dataService,
        IMemoryCache cache)
    {
        const string cacheKey = "categories_list_v2";
        
        if (!cache.TryGetValue(cacheKey, out var cachedCategories))
        {
            var categories = await dataService.GetCategoriesAsync();
            
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Priority = CacheItemPriority.High
            };
            
            cache.Set(cacheKey, categories, cacheOptions);
            cachedCategories = categories;
        }

        return Results.Ok(cachedCategories);
    }

    private static async Task<IResult> GetCategoryById(
        int id,
        IDataService dataService)
    {
        var category = await dataService.GetCategoryByIdAsync(id);
        
        return category != null 
            ? Results.Ok(category) 
            : Results.NotFound($"Categoría con ID {id} no encontrada");
    }

    private static async Task<IResult> CreateCategory(
        CreateCategoryDto createCategoryDto,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var category = await dataService.CreateCategoryAsync(createCategoryDto);
            
            // Invalidar caché
            cache.Remove("categories_list_v2");
            cache.Remove("categories_list");
            
            return Results.Created($"/api/categories/{category.Id}", category);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al crear categoría: {ex.Message}");
        }
    }

    private static async Task<IResult> UpdateCategory(
        int id,
        UpdateCategoryDto updateCategoryDto,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var category = await dataService.UpdateCategoryAsync(id, updateCategoryDto);
            
            if (category == null)
            {
                return Results.NotFound($"Categoría con ID {id} no encontrada");
            }
            
            // Invalidar caché
            cache.Remove("categories_list_v2");
            cache.Remove("categories_list");
            cache.Remove("products_list_v2");
            cache.Remove("products_list");
            
            return Results.Ok(category);
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al actualizar categoría: {ex.Message}");
        }
    }

    private static async Task<IResult> DeleteCategory(
        int id,
        IDataService dataService,
        IMemoryCache cache)
    {
        try
        {
            var deleted = await dataService.DeleteCategoryAsync(id);
            
            if (!deleted)
            {
                return Results.BadRequest($"No se puede eliminar la categoría con ID {id}. Puede que no exista o tenga productos asociados.");
            }
            
            // Invalidar caché
            cache.Remove("categories_list_v2");
            cache.Remove("categories_list");
            
            return Results.NoContent();
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Error al eliminar categoría: {ex.Message}");
        }
    }
}