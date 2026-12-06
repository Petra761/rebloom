using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class SemillaDatosTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("semilla"));

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    private async Task EjecutarSemillaAsync()
    {
        await using var alcance = fabrica.Services.CreateAsyncScope();
        var proveedor = alcance.ServiceProvider;
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?> { ["SEED_CONTRASENA_DEMO"] = "demo-pruebas" }
            )
            .Build();
        var semilla = new SemillaDatos(
            proveedor.GetRequiredService<AppDbContext>(),
            proveedor.GetRequiredService<IPasswordHasher<Usuario>>(),
            configuracion,
            NullLogger<SemillaDatos>.Instance
        );
        await semilla.EjecutarAsync();
    }

    [Fact]
    public async Task Semilla_CargaDatosDeDemoUnaSolaVez()
    {
        await EjecutarSemillaAsync();
        await EjecutarSemillaAsync();

        var (usuarios, lotes, precios, todosDemo) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Usuarios.CountAsync(),
                await db.Lotes.CountAsync(l => l.Estado == EstadoLote.Published),
                await db.PreciosCentro.CountAsync(p => p.VigenteHasta == null),
                await db.Lotes.AllAsync(l => l.EsDatoPrueba)
            )
        );

        // 1 admin y 3 cuentas por actor (negocio, reciclador, centro), como en cuentas-demo.md.
        Assert.Equal(10, usuarios);
        Assert.Equal(7, lotes);
        Assert.Equal(6, precios);
        Assert.True(todosDemo);
    }
}
