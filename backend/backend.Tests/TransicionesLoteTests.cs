using Microsoft.AspNetCore.Http;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Tests;

public class TransicionesLoteTests
{
    private static readonly DateTime Ahora = new(2026, 12, 6, 18, 0, 0, DateTimeKind.Utc);

    /// <summary>Todas las flechas del diagrama del contrato.</summary>
    public static TheoryData<AccionLote, EstadoLote, EstadoLote> Validas =>
        new()
        {
            { AccionLote.Reservar, EstadoLote.Published, EstadoLote.Reserved },
            { AccionLote.LiberarReserva, EstadoLote.Reserved, EstadoLote.Published },
            { AccionLote.Recoger, EstadoLote.Reserved, EstadoLote.Collected },
            { AccionLote.ReportarNoDisponible, EstadoLote.Reserved, EstadoLote.Closed },
            { AccionLote.Entregar, EstadoLote.Collected, EstadoLote.Delivered },
            { AccionLote.RecibirCompleto, EstadoLote.Delivered, EstadoLote.Received },
            { AccionLote.RecibirConRechazo, EstadoLote.Delivered, EstadoLote.PartiallyRejected },
            { AccionLote.Retirar, EstadoLote.Published, EstadoLote.Closed },
        };

    [Theory]
    [MemberData(nameof(Validas))]
    public void Aplicar_TransicionDelDiagrama_CambiaEstadoVersionEHistorial(
        AccionLote accion,
        EstadoLote desde,
        EstadoLote hacia
    )
    {
        var usuario = Guid.NewGuid();
        var lote = new Lote
        {
            Id = Guid.NewGuid(),
            Estado = desde,
            Version = 3,
        };

        var historial = TransicionesLote.Aplicar(lote, accion, usuario, OrigenCambio.App, Ahora);

        Assert.Equal(hacia, lote.Estado);
        Assert.Equal(4, lote.Version);
        Assert.Equal(Ahora, lote.ActualizadoEn);
        Assert.Equal(lote.Id, historial.LoteId);
        Assert.Equal(desde, historial.EstadoAnterior);
        Assert.Equal(hacia, historial.EstadoNuevo);
        Assert.Equal(usuario, historial.CambiadoPor);
        Assert.Equal(OrigenCambio.App, historial.Origen);
    }

    [Fact]
    public void Aplicar_DesdeCualquierOtroEstado_Lanza409ConEstadoActualYNoCambiaNada()
    {
        foreach (var accion in Enum.GetValues<AccionLote>())
        {
            foreach (var estado in Enum.GetValues<EstadoLote>())
            {
                if (estado == TransicionesLote.Origen(accion))
                {
                    continue;
                }
                var lote = new Lote { Estado = estado, Version = 1 };

                var error = Assert.Throws<ErrorDeNegocio>(() =>
                    TransicionesLote.Aplicar(lote, accion, null, OrigenCambio.Sistema, Ahora)
                );

                Assert.Equal(CodigosError.TransicionInvalida, error.Codigo);
                Assert.Equal(StatusCodes.Status409Conflict, error.Estado);
                var estadoActual = error
                    .Detalle!.GetType()
                    .GetProperty("estadoActual")!
                    .GetValue(error.Detalle);
                Assert.Equal(CodigosLote.DeEstado(estado), estadoActual);
                Assert.Equal(estado, lote.Estado);
                Assert.Equal(1, lote.Version);
            }
        }
    }

    [Fact]
    public void Retirar_NoCierraUnLoteReservado()
    {
        Assert.False(TransicionesLote.EsPosible(EstadoLote.Reserved, AccionLote.Retirar));
        Assert.True(
            TransicionesLote.EsPosible(EstadoLote.Reserved, AccionLote.ReportarNoDisponible)
        );
    }

    [Fact]
    public void RegistrarPublicacion_EsLaPrimeraFilaSinEstadoAnterior()
    {
        var usuario = Guid.NewGuid();
        var lote = new Lote { Id = Guid.NewGuid() };

        var historial = TransicionesLote.RegistrarPublicacion(lote, usuario, Ahora);

        Assert.Null(historial.EstadoAnterior);
        Assert.Equal(EstadoLote.Published, historial.EstadoNuevo);
        Assert.Equal(usuario, historial.CambiadoPor);
        Assert.Equal(lote.Id, historial.LoteId);
    }
}
