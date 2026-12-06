using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Secretos: backend/.env se carga como variables de entorno y se lee por IConfiguration.
// En Render o en el CI no hay archivo: las variables vienen del panel o del workflow.
var archivoEnv = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (!builder.Environment.IsEnvironment("Testing") && File.Exists(archivoEnv))
{
    DotNetEnv.Env.NoClobber().Load(archivoEnv);
    builder.Configuration.AddEnvironmentVariables();
}

builder.Services.AddControllers();
builder.Services.AddRebloomErrores();
builder.Services.AddRebloomAutenticacion();
builder.Services.AddRebloomCors();
builder.Services.AddRebloomOpenApi();

builder.Services.AddDbContext<AppDbContext>(
    (proveedor, opciones) =>
        opciones.UseNpgsql(
            proveedor.GetRequiredService<IConfiguration>().GetConnectionString("Default"),
            AppDbContext.ConfigurarNpgsql
        )
);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Repositorios y servicios de cada parte se registran aquí (ver docs/arquitectura/plan-backend.md).
builder.Services.AddScoped<IClaveIdempotenciaRepository, ClaveIdempotenciaRepository>();
builder.Services.AddScoped<IIdempotenciaService, IdempotenciaService>();

var app = builder.Build();

// Migraciones y datos de demostración al arrancar, solo si se pide (DB_INICIALIZAR=true).
if (app.Configuration.GetValue<bool>("DB_INICIALIZAR"))
{
    await SemillaDatos.InicializarAsync(app.Services);
}

app.UseExceptionHandler();
app.UseRebloomCodigosDeEstado();
app.UseCors(ExtensionesServicios.PoliticaCors);
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<IdempotenciaMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

app.MapControllers();

app.Run();

/// <summary>Visible para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
