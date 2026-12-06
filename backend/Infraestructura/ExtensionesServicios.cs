using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Registro de piezas transversales para que <c>Program.cs</c> quede corto.
/// La configuración se lee de forma diferida (al resolver opciones), no al arrancar.
/// </summary>
public static class ExtensionesServicios
{
    public const string PoliticaCors = "Frontend";

    /// <summary>ProblemDetails, manejador global y validación como <c>400 datos_invalidos</c>.</summary>
    public static IServiceCollection AddRebloomErrores(this IServiceCollection servicios)
    {
        servicios.AddProblemDetails();
        servicios.AddExceptionHandler<ManejadorErrores>();
        servicios.Configure<ApiBehaviorOptions>(opciones =>
        {
            opciones.InvalidModelStateResponseFactory = contexto =>
            {
                var campos = contexto
                    .ModelState.Where(entrada => entrada.Value?.Errors.Count > 0)
                    .Select(entrada => entrada.Key)
                    .ToArray();
                var problema = Problemas.Crear(
                    StatusCodes.Status400BadRequest,
                    CodigosError.DatosInvalidos,
                    new { campos }
                );
                return new BadRequestObjectResult(problema)
                {
                    ContentTypes = { "application/problem+json" },
                };
            };
        });
        return servicios;
    }

    /// <summary>JWT Bearer con el claim <c>rol</c>, políticas por rol y token obligatorio por defecto.</summary>
    public static IServiceCollection AddRebloomAutenticacion(this IServiceCollection servicios)
    {
        servicios.AddSingleton(proveedor =>
            JwtOpciones.Leer(proveedor.GetRequiredService<IConfiguration>())
        );

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        servicios
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtOpciones>(
                (opciones, jwt) =>
                {
                    opciones.MapInboundClaims = false;
                    opciones.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Emisor,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt.Clave)
                        ),
                        NameClaimType = "sub",
                        RoleClaimType = "rol",
                        ClockSkew = TimeSpan.FromMinutes(1),
                    };
                }
            );

        servicios
            .AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Politicas.SoloGenerador, p => p.RequireRole(Roles.Generador))
            .AddPolicy(Politicas.SoloReciclador, p => p.RequireRole(Roles.Reciclador))
            .AddPolicy(Politicas.SoloCentro, p => p.RequireRole(Roles.Centro))
            .AddPolicy(Politicas.GeneradorOReciclador, p =>
                p.RequireRole(Roles.Generador, Roles.Reciclador)
            );

        return servicios;
    }

    /// <summary>CORS desde <c>CORS_ORIGENES</c> (separados por coma).</summary>
    public static IServiceCollection AddRebloomCors(this IServiceCollection servicios)
    {
        servicios.AddCors();
        servicios
            .AddOptions<CorsOptions>()
            .Configure<IConfiguration>(
                (opciones, configuracion) =>
                {
                    var origenes = (configuracion["CORS_ORIGENES"] ?? string.Empty).Split(
                        ',',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                    );
                    opciones.AddPolicy(PoliticaCors, politica =>
                        politica
                            .WithOrigins(origenes)
                            .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                            .WithHeaders(
                                "Authorization",
                                "Content-Type",
                                "Idempotency-Key",
                                "Accept-Language"
                            )
                    );
                }
            );
        return servicios;
    }

    /// <summary>Documento OpenAPI con el esquema Bearer para probar desde la interfaz.</summary>
    public static IServiceCollection AddRebloomOpenApi(this IServiceCollection servicios)
    {
        servicios.AddOpenApi(opciones =>
        {
            opciones.AddDocumentTransformer(
                (documento, _, _) =>
                {
                    documento.Components ??= new OpenApiComponents();
                    documento.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();
                    documento.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "Token de POST /api/auth/login",
                    };
                    return Task.CompletedTask;
                }
            );
        });
        return servicios;
    }

    /// <summary>Completa con ProblemDetails las respuestas de error sin cuerpo (401, 403, 404…).</summary>
    public static IApplicationBuilder UseRebloomCodigosDeEstado(this IApplicationBuilder app) =>
        app.UseStatusCodePages(async contexto =>
        {
            var http = contexto.HttpContext;
            var estado = http.Response.StatusCode;
            await Problemas.EscribirAsync(http, estado, Problemas.CodigoPorEstado(estado));
        });
}
