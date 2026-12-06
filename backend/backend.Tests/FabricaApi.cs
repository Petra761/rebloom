using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Rebloom.Tests;

/// <summary>
/// Levanta la API en memoria con configuración de prueba (sin backend/.env ni base de datos).
/// </summary>
public class FabricaApi : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("JWT_CLAVE", "clave-solo-para-pruebas-de-32-caracteres-o-mas");
        builder.UseSetting("JWT_EMISOR", "rebloom-pruebas");
        builder.UseSetting("CORS_ORIGENES", "http://localhost:5173");
        builder.UseSetting(
            "ConnectionStrings:Default",
            "Host=localhost;Database=pruebas;Username=pruebas;Password=pruebas"
        );
    }
}
