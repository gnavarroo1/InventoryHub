using Microsoft.Extensions.Caching.Memory;
using ServerApp.Services;
using ServerApp.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        policy =>
        {
            policy.WithOrigins("https://localhost:5001", "http://localhost:5000", "http://localhost:5081", "https://localhost:7199")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Agregar servicios de caché y compresión
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Registrar servicios de datos
builder.Services.AddSingleton<IDataService, InMemoryDataService>();

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "InventoryHub API", 
        Version = "v1",
        Description = "API para gestión de inventario con productos y categorías"
    });
});

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseResponseCompression();

// Habilitar CORS
app.UseCors("AllowBlazorClient");

// Configurar endpoints
app.MapProductEndpoints();
app.MapCategoryEndpoints();

app.Run();
