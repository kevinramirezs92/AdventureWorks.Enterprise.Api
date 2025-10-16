using AdventureWorks.Enterprise.WebApp.Components;
using AdventureWorks.Enterprise.WebApp.Services;

/// <summary>
/// Clase principal de inicio para la aplicación Blazor AdventureWorks Enterprise.
/// Configura los servicios, la inyección de dependencias y el pipeline de solicitudes HTTP.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Lee la configuración de la URL base y la clave de API para el servicio de API.
/// </summary>
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
var apiKey = builder.Configuration["ApiSettings:ApiKey"];

/// <summary>
/// Registra el servicio <see cref="ApiService"/> y configura <see cref="HttpClient"/> con la URL base y la clave de API.
/// </summary>
builder.Services.AddHttpClient<ApiService>(client =>
{
    if (!string.IsNullOrWhiteSpace(apiBaseUrl))
        client.BaseAddress = new Uri(apiBaseUrl);

    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
});

/// <summary>
/// Agrega los servicios necesarios para los componentes interactivos de Razor.
/// </summary>
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

/// <summary>
/// Construye la aplicación web.
/// </summary>
var app = builder.Build();

/// <summary>
/// Configura el pipeline de solicitudes HTTP.
/// Incluye manejo de excepciones y HSTS en entornos de producción.
/// </summary>
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // El valor predeterminado de HSTS es 30 días. Puede cambiarse para escenarios de producción.
    app.UseHsts();
}

/// <summary>
/// Habilita la redirección HTTPS.
/// </summary>
app.UseHttpsRedirection();

/// <summary>
/// Habilita el uso de archivos estáticos.
/// </summary>
app.UseStaticFiles();

/// <summary>
/// Habilita la protección contra ataques CSRF.
/// </summary>
app.UseAntiforgery();

/// <summary>
/// Mapea los componentes Razor y habilita el modo de renderizado interactivo en el servidor.
/// </summary>
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

/// <summary>
/// Ejecuta la aplicación.
/// </summary>
app.Run();
