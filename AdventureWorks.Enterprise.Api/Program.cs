using AdventureWorks.Enterprise.Api.Data;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api;

/// <summary>
/// Punto de entrada principal para la API AdventureWorks.
/// Configura los servicios, el contexto de base de datos y el pipeline de solicitudes HTTP.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Configura AdventureWorksDbContext para usar SQL Server con la cadena de conexión 'DefaultConnection'.
/// </summary>
builder.Services.AddDbContext<AdventureWorksDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

/// <summary>
/// Agrega servicios para controladores, explorador de endpoints y Swagger para documentación.
/// </summary>
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/// <summary>
/// Configura el pipeline de solicitudes HTTP.
/// Incluye Swagger en entorno de desarrollo.
/// </summary>
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/// <summary>
/// Agrega el middleware para validación de clave API.
/// </summary>
app.UseMiddleware<ApiKeyMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
