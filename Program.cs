using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using FitForceAPI.Data;

// =========================================================================
// FITFORCE API - Configuración principal de la aplicación
// Framework: ASP.NET Core 8 Web API
// Autor: Proyecto Escolar - App de Rutinas de Ejercicio
// Listo para despliegue en Render.com
// =========================================================================

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// CONFIGURACIÓN DEL PUERTO PARA RENDER
// =========================================================================

// Render proporciona el puerto a través de la variable de entorno PORT
// Si no existe (desarrollo local), usará los puertos de launchSettings.json
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://*:{port}");

// =========================================================================
// CONFIGURACIÓN DE SERVICIOS
// =========================================================================

// Configuración de Entity Framework Core con SQL Server
// Se prioriza la variable de entorno para Render, si no existe usa appsettings.json
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<FitForceDbContext>(options =>
    options.UseSqlServer(connectionString));

// Agregar controladores con configuración JSON para evitar ciclos de referencia
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Mantener los nombres de propiedades como están definidos en C#
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        // Manejar referencias circulares
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Configuración de Swagger / OpenAPI para documentación
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FitForce API",
        Version = "v1",
        Description = "API REST para la aplicación móvil de rutinas de ejercicio FitForce. " +
                     "Permite registro y login de usuarios, gestión de rutinas de ejercicio y " +
                     "acceso a catálogos del sistema.",
        Contact = new OpenApiContact
        {
            Name = "Proyecto Escolar",
            Email = "contacto@fitforce.app"
        }
    });

    // Agrupar endpoints por controlador
    options.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] });
});

// Configuración de CORS para permitir llamadas desde cualquier origen
// Política "AllowAll" para pruebas y desarrollo de app móvil
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()    // Permitir cualquier origen
              .AllowAnyHeader()    // Permitir cualquier header
              .AllowAnyMethod();   // Permitir cualquier método HTTP
    });
});

var app = builder.Build();

// =========================================================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// =========================================================================

// Habilitar Swagger SIEMPRE (desarrollo y producción)
// Esto permite probar la API desde el navegador tanto local como en Render
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FitForce API v1");
    // Swagger disponible en la raíz "/" para facilitar acceso
    options.RoutePrefix = string.Empty;
});

// Aplicar la política CORS configurada (IMPORTANTE: debe ir antes de otros middlewares)
app.UseCors("AllowAll");

// NO usar HTTPS redirection en Render (Render maneja HTTPS automáticamente)
// Solo habilitarlo en desarrollo local
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Habilitar autorización (para futuras implementaciones de JWT)
app.UseAuthorization();

// Mapear controladores
app.MapControllers();

// Endpoint de health check para Render y monitoreo
app.MapGet("/health", () => Results.Ok(new { 
    status = "healthy", 
    timestamp = DateTime.UtcNow,
    version = "v1",
    environment = app.Environment.EnvironmentName
}));

// =========================================================================
// INICIALIZACIÓN DE LA BASE DE DATOS
// =========================================================================

// Nota: No usamos migraciones para evitar recrear la BD.
// La BD ya existe en el servidor remoto con las tablas creadas.
// Solo verificamos la conexión al iniciar.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FitForceDbContext>();
    try
    {
        // Verificar que podemos conectar a la base de datos
        var canConnect = await context.Database.CanConnectAsync();
        if (canConnect)
        {
            Console.WriteLine("✅ Conexión a la base de datos establecida correctamente.");
        }
        else
        {
            Console.WriteLine("⚠️ No se pudo conectar a la base de datos.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error al conectar con la base de datos: {ex.Message}");
        // No lanzamos excepción para que la app pueda iniciar aunque la BD falle
    }
}

// Imprimir información de inicio
Console.WriteLine("=========================================");
Console.WriteLine("🏋️ FitForce API iniciada correctamente");
Console.WriteLine($"📍 Entorno: {app.Environment.EnvironmentName}");
Console.WriteLine($"🔌 Puerto: {port}");
Console.WriteLine("📖 Swagger UI disponible en la raíz (/)");
Console.WriteLine("=========================================");

// Iniciar la aplicación
app.Run();