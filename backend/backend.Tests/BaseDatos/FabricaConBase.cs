using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Rebloom.Api.Data;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

/// <summary>La API en memoria contra una base real, con un controlador de eco solo para pruebas.</summary>
public class FabricaConBase(string cadena) : WebApplicationFactory<Program>
{
    public const string ClaveJwt = "clave-solo-para-pruebas-de-32-caracteres-o-mas";
    public const string Emisor = "rebloom-pruebas";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("JWT_CLAVE", ClaveJwt);
        builder.UseSetting("JWT_EMISOR", Emisor);
        builder.UseSetting("CORS_ORIGENES", "http://localhost:5173");
        builder.UseSetting("ConnectionStrings:Default", cadena);
        builder.ConfigureTestServices(servicios =>
            servicios.AddControllers().AddApplicationPart(typeof(EcoController).Assembly)
        );
    }

    public async Task MigrarAsync()
    {
        await using var alcance = Services.CreateAsyncScope();
        await alcance.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public async Task<T> ConBaseAsync<T>(Func<AppDbContext, Task<T>> accion)
    {
        await using var alcance = Services.CreateAsyncScope();
        return await accion(alcance.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<Usuario> CrearUsuarioAsync(RolUsuario rol)
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Rol = rol,
            NombreVisible = "Prueba",
            Email = $"{Guid.NewGuid():N}@pruebas.bo",
            PasswordHash = "sin-uso",
        };
        await ConBaseAsync(async db =>
        {
            db.Usuarios.Add(usuario);
            return await db.SaveChangesAsync();
        });
        return usuario;
    }

    public static string TokenPara(Usuario usuario) =>
        new JsonWebTokenHandler().CreateToken(
            new SecurityTokenDescriptor
            {
                Issuer = Emisor,
                Expires = DateTime.UtcNow.AddHours(1),
                Claims = new Dictionary<string, object>
                {
                    ["sub"] = usuario.Id.ToString(),
                    ["rol"] = Roles.DeRol(usuario.Rol),
                },
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(ClaveJwt)),
                    SecurityAlgorithms.HmacSha256
                ),
            }
        );
}
