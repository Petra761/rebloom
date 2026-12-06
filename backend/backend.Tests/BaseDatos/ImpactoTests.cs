using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class ImpactoTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("impacto"));
    private ApiDePrueba api = null!;
    private Usuario generador = null!;
    private Usuario reciclador = null!;
    private Usuario encargado = null!;
    private Guid centroId;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        api = new ApiDePrueba(fabrica);
        generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        await api.CrearOrganizacionAsync(generador, TipoOrganizacion.Negocio);
        reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        encargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        centroId = await api.CrearOrganizacionAsync(encargado, TipoOrganizacion.CentroAcopio);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task Impacto_SeparaLosKgYSumaLoRecibido()
    {
        var antes = await ImpactoAsync();

        // Un recorrido completo con rechazo y un lote solo publicado.
        var completo = await api.HastaEntregaAsync(
            generador,
            reciclador,
            centroId,
            kgDeclarados: 100m,
            kgRecogidos: 80m
        );
        var recepcion = await api.PostAsync(
            encargado,
            $"/api/lotes/{completo}/recepcion",
            new
            {
                kgRecibidos = 78m,
                kgAceptados = 70m,
                motivoRechazo = "Húmedo",
                precioPorKgAplicado = 1.20m,
            }
        );
        Assert.Equal(HttpStatusCode.Created, recepcion.StatusCode);
        await api.PublicarAsync(generador, kg: 10m);

        var despues = await ImpactoAsync();

        Assert.Equal(2, Diferencia(antes, despues, "lotesPublicados"));
        Assert.Equal(1, Diferencia(antes, despues, "lotesReservados"));
        Assert.Equal(1, Diferencia(antes, despues, "lotesRecogidos"));
        Assert.Equal(110m, Diferencia(antes, despues, "kgPublicados"));
        Assert.Equal(80m, Diferencia(antes, despues, "kgRecogidos"));
        Assert.Equal(70m, Diferencia(antes, despues, "kgAceptados"));
        Assert.Equal(8m, Diferencia(antes, despues, "kgRechazados"));
        Assert.Equal(84m, Diferencia(antes, despues, "valorReferencialBs"));
    }

    [Fact]
    public async Task Impacto_AvisaCuandoIncluyeDatosDemo()
    {
        var loteId = await api.PublicarAsync(generador);
        await fabrica.ConBaseAsync(async db =>
        {
            var lote = await db.Lotes.SingleAsync(l => l.Id == loteId);
            lote.EsDatoPrueba = true;
            return await db.SaveChangesAsync();
        });

        var impacto = await ImpactoAsync();

        Assert.True(impacto.GetProperty("incluyeDatosDemo").GetBoolean());
        Assert.Equal(JsonValueKind.String, impacto.GetProperty("calculadoEn").ValueKind);
    }

    private async Task<JsonElement> ImpactoAsync()
    {
        var respuesta = await api.GetAsync(reciclador, "/api/impacto");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        return await ApiDePrueba.LeerAsync(respuesta);
    }

    private static decimal Diferencia(JsonElement antes, JsonElement despues, string campo) =>
        despues.GetProperty(campo).GetDecimal() - antes.GetProperty(campo).GetDecimal();
}
