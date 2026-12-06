using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services;
using Rebloom.Api.Services.Ia;
using Rebloom.Api.Services.Lotes;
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

// Parte 2: autenticación y fotos.
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IZonaRepository, ZonaRepository>();
builder.Services.AddScoped<IFotoRepository, FotoRepository>();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddScoped<IAutenticacionService, AutenticacionService>();
builder.Services.AddScoped<IFotoService, FotoService>();

// Parte 3: IA. Cada clasificador se registra con una clave y se elige con IA_PROVEEDOR.
builder.Services.AddSingleton(proveedor =>
    IaOpciones.Leer(proveedor.GetRequiredService<IConfiguration>())
);
builder.Services.AddKeyedScoped<IClasificadorMateriales, ClasificadorFalso>(
    ClasificadorFalso.Nombre
);
builder.Services.AddSingleton<PromptProvider>();
builder.Services.AddHttpClient<GroqClient>(cliente =>
    cliente.BaseAddress = new Uri("https://api.groq.com/openai/v1/")
);
builder.Services.AddKeyedScoped<IClasificadorMateriales, GroqClasificadorMaterialesService>(
    GroqClasificadorMaterialesService.Nombre
);
// Transcripción de audio: misma clave IA_PROVEEDOR que el clasificador.
builder.Services.AddKeyedScoped<ITranscriptor, TranscriptorFalso>(TranscriptorFalso.Nombre);
builder.Services.AddHttpClient<GroqTranscriptionClient>();
builder.Services.AddKeyedScoped<ITranscriptor>(
    GroqTranscriptionClient.Nombre,
    (proveedor, _) => proveedor.GetRequiredService<GroqTranscriptionClient>()
);
builder.Services.AddScoped<ITranscripcionService, TranscripcionService>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
builder.Services.AddScoped<IClasificacionRepository, ClasificacionRepository>();
builder.Services.AddScoped<IClasificacionService, ClasificacionService>();

// Parte 4: lotes. TransicionesLote es estática; el vencimiento de reservas lo reutiliza la parte 5.
builder.Services.AddScoped<ILoteRepository, LoteRepository>();
builder.Services.AddScoped<IPrecioRepository, PrecioRepository>();
builder.Services.AddScoped<IOrganizacionRepository, OrganizacionRepository>();
builder.Services.AddScoped<IVencimientoReservas, VencimientoReservas>();
builder.Services.AddScoped<ILoteService, LoteService>();

// Parte 5: reservas (sin función SQL: la atomicidad la da SaveChanges con version e índice único).
builder.Services.AddScoped<IReservaService, ReservaService>();

// Parte 6: recogida, entrega y recepción.
builder.Services.AddScoped<IOperacionLoteService, OperacionLoteService>();

// Parte 7: centros, precios e impacto (sin vistas SQL).
builder.Services.AddScoped<IImpactoRepository, ImpactoRepository>();
builder.Services.AddScoped<ICentroService, CentroService>();
builder.Services.AddScoped<IPrecioService, PrecioService>();
builder.Services.AddScoped<IImpactoService, ImpactoService>();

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
