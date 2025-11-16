using ApiProductos.Models; // 👈 Cambiado desde ApiProductos.Data
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------
// 🔌 Registrar la clase DbConexion para MySQL
// ---------------------------------------------------
builder.Services.AddScoped<DbConexion>();

// ---------------------------------------------------
// 🌐 Configurar CORS para permitir Angular
// ---------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });

    // Política general si la necesitás
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ---------------------------------------------------
// ⚙️ Agregar controladores y Swagger
// ---------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Productos",
        Version = "v1",
        Description = "API REST para la gestión de productos - Programación II"
    });
});

// ---------------------------------------------------
// 🚀 Construir la aplicación
// ---------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------
// 🧩 Middleware de desarrollo
// ---------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Productos v1");
        c.RoutePrefix = string.Empty; // Swagger en raíz
    });
}

// ---------------------------------------------------
// 🧱 Configuración general del pipeline
// ---------------------------------------------------
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

// ---------------------------------------------------
// 🔍 Endpoint de prueba
// ---------------------------------------------------
app.MapGet("/", () => new
{
    message = "✅ API de Productos funcionando correctamente",
    endpoints = new[]
    {
        "GET /api/productos",
        "GET /api/productos/{id}",
        "POST /api/productos",
        "PUT /api/productos/{id}",
        "DELETE /api/productos/{id}",
        "GET /swagger"
    }
}).WithName("HealthCheck");

app.Run();
