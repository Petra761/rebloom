using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Api.Services;

/// <summary>
/// Cada operación cambia el lote con <see cref="TransicionesLote"/> y guarda todo (recogida,
/// entrega, incidencia, reserva e historial) en un solo <c>SaveChanges</c>. Si otra petición
/// cambió el lote antes, responde <c>409 transicion_invalida</c> con el estado actual.
/// </summary>
public class OperacionLoteService(
    ILoteRepository lotes,
    IOrganizacionRepository organizaciones,
    IPrecioRepository precios,
    IVencimientoReservas vencimiento,
    ILoteService lotesServicio,
    TimeProvider reloj
) : IOperacionLoteService
{
    /// <summary>Límite de numeric(10,2) en pesos y precios.</summary>
    private const decimal ValorMaximo = 100_000_000m;

    public async Task<LoteDetalleDto> RecogerAsync(
        Guid loteId,
        Guid recicladorId,
        RegistrarRecogidaDto datos,
        CancellationToken cancelacion
    )
    {
        var campos = new List<string>();
        TipoIncidencia? reporte = null;
        if (datos.Reporte is not null)
        {
            reporte = CodigosLote.AReporte(datos.Reporte);
            if (reporte is null)
            {
                campos.Add("reporte");
            }
        }
        if (datos.KgRecogidos is { } kg && !EsPesoValido(kg, permiteCero: true))
        {
            campos.Add("kgRecogidos");
        }
        if (campos.Count > 0)
        {
            throw DatosInvalidos([.. campos]);
        }

        await vencimiento.VencerAsync(loteId, cancelacion);
        var lote = await lotes.BuscarAsync(loteId, cancelacion) ?? throw NoEncontrado();
        var mias = lote.Reservas.Where(r => r.RecicladorId == recicladorId).ToList();
        if (mias.Count == 0)
        {
            throw NoEncontrado();
        }
        // Tuvo una reserva pero ya no está vigente (venció, la canceló o ya recogió).
        var reserva = mias.FirstOrDefault(r => r.Estado == EstadoReserva.Confirmed)
            ?? throw TransicionesLote.TransicionInvalida(lote.Estado);

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        var nota = string.IsNullOrWhiteSpace(datos.Nota) ? null : datos.Nota.Trim();
        reserva.Estado = EstadoReserva.Completed;
        reserva.FinalizadaEn = ahora;
        if (reporte is not null)
        {
            lotes.AgregarIncidencia(
                new Incidencia
                {
                    Id = Guid.NewGuid(),
                    LoteId = loteId,
                    ReservaId = reserva.Id,
                    ReportadoPor = recicladorId,
                    Tipo = reporte.Value,
                    Descripcion = nota,
                    CreadoEn = ahora,
                }
            );
        }

        HistorialEstadoLote historial;
        if (reporte == TipoIncidencia.NoDisponible)
        {
            // El material no estaba: no hay recogida y el lote termina sin llegar a un centro.
            historial = TransicionesLote.Aplicar(
                lote,
                AccionLote.ReportarNoDisponible,
                recicladorId,
                OrigenCambio.App,
                ahora,
                "Reporte NOT_AVAILABLE"
            );
        }
        else
        {
            lotes.AgregarRecogida(
                new Recogida
                {
                    Id = Guid.NewGuid(),
                    ReservaId = reserva.Id,
                    LoteId = loteId,
                    RecicladorId = recicladorId,
                    PesoRecogidoKg = datos.KgRecogidos,
                    // El contrato no dice si se pesó con balanza.
                    PesoFueMedido = false,
                    Notas = nota,
                    RecogidoEn = ahora,
                    SincronizadoEn = ahora,
                }
            );
            historial = TransicionesLote.Aplicar(
                lote,
                AccionLote.Recoger,
                recicladorId,
                OrigenCambio.App,
                ahora,
                reporte is null ? null : "Reporte CONTENT_MISMATCH"
            );
        }
        lotes.AgregarHistorial(historial);
        await GuardarAsync(lote, cancelacion);
        return await lotesServicio.ObtenerAsync(
            loteId,
            recicladorId,
            RolUsuario.Recycler,
            cancelacion
        );
    }

    public async Task<LoteDetalleDto> EntregarAsync(
        Guid loteId,
        Guid recicladorId,
        RegistrarEntregaDto datos,
        CancellationToken cancelacion
    )
    {
        var centroId = datos.CentroId!.Value;
        if (!await organizaciones.EsCentroAsync(centroId, cancelacion))
        {
            throw DatosInvalidos("centroId");
        }

        var lote = await lotes.BuscarAsync(loteId, cancelacion) ?? throw NoEncontrado();
        var mias = lote.Reservas.Where(r => r.RecicladorId == recicladorId).ToList();
        if (mias.Count == 0)
        {
            throw NoEncontrado();
        }
        if (!TransicionesLote.EsPosible(lote.Estado, AccionLote.Entregar))
        {
            throw TransicionesLote.TransicionInvalida(lote.Estado);
        }
        // COLLECTED, pero la recogida la hizo otro reciclador.
        var recogida = mias.Select(r => r.Recogida).FirstOrDefault(r => r is not null)
            ?? throw NoEncontrado();

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        lotes.AgregarEntrega(
            new Entrega
            {
                Id = Guid.NewGuid(),
                LoteId = loteId,
                RecogidaId = recogida.Id,
                CentroId = centroId,
                RecicladorId = recicladorId,
                Estado = EstadoEntrega.Entregada,
                EntregadoEn = ahora,
            }
        );
        lotes.AgregarHistorial(
            TransicionesLote.Aplicar(
                lote,
                AccionLote.Entregar,
                recicladorId,
                OrigenCambio.App,
                ahora
            )
        );
        await GuardarAsync(lote, cancelacion);
        return await lotesServicio.ObtenerAsync(
            loteId,
            recicladorId,
            RolUsuario.Recycler,
            cancelacion
        );
    }

    public async Task<RecepcionDto> RecibirAsync(
        Guid loteId,
        Guid usuarioId,
        RegistrarRecepcionDto datos,
        CancellationToken cancelacion
    )
    {
        var recibidos = datos.KgRecibidos!.Value;
        var aceptados = datos.KgAceptados!.Value;
        var campos = new List<string>();
        var recibidosValidos = EsPesoValido(recibidos, permiteCero: false);
        if (!recibidosValidos)
        {
            campos.Add("kgRecibidos");
        }
        var aceptadosValidos =
            EsPesoValido(aceptados, permiteCero: true)
            && (!recibidosValidos || aceptados <= recibidos);
        if (!aceptadosValidos)
        {
            campos.Add("kgAceptados");
        }
        if (datos.PrecioPorKgAplicado is { } p && !EsPesoValido(p, permiteCero: true))
        {
            campos.Add("precioPorKgAplicado");
        }
        var rechazados = recibidos - aceptados;
        var motivo = string.IsNullOrWhiteSpace(datos.MotivoRechazo)
            ? null
            : datos.MotivoRechazo.Trim();
        if (recibidosValidos && aceptadosValidos && rechazados > 0 && motivo is null)
        {
            campos.Add("motivoRechazo");
        }
        if (campos.Count > 0)
        {
            throw DatosInvalidos([.. campos]);
        }

        // Solo un miembro del centro de la entrega puede ver y recibir el lote.
        var lote = await lotes.BuscarAsync(loteId, cancelacion) ?? throw NoEncontrado();
        var entrega = lote.Entrega;
        if (
            entrega is null
            || !await organizaciones.EsMiembroAsync(usuarioId, entrega.CentroId, cancelacion)
        )
        {
            throw NoEncontrado();
        }
        var accion = rechazados > 0 ? AccionLote.RecibirConRechazo : AccionLote.RecibirCompleto;
        if (!TransicionesLote.EsPosible(lote.Estado, accion))
        {
            throw TransicionesLote.TransicionInvalida(lote.Estado);
        }

        decimal? precio = datos.PrecioPorKgAplicado;
        long? precioId = null;
        if (precio is null)
        {
            var vigente = await precios.BuscarVigenteAsync(
                entrega.CentroId,
                lote.MaterialCodigo,
                cancelacion
            );
            precio = vigente?.PrecioPorKg;
            precioId = vigente?.Id;
        }

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        entrega.Estado = rechazados > 0 ? EstadoEntrega.RechazadaParcial : EstadoEntrega.Recibida;
        entrega.PesoRecibidoKg = recibidos;
        entrega.PesoAceptadoKg = aceptados;
        entrega.PesoRechazadoKg = rechazados;
        entrega.MotivoRechazo = rechazados > 0 ? motivo : null;
        entrega.PrecioPorKgAplicado = precio;
        entrega.PrecioAplicadoId = precioId;
        entrega.ValorReferencialBob = precio is { } bs
            ? Math.Round(aceptados * bs, 2, MidpointRounding.AwayFromZero)
            : null;
        entrega.RecibidoPor = usuarioId;
        entrega.RecibidoEn = ahora;
        lotes.AgregarHistorial(
            TransicionesLote.Aplicar(lote, accion, usuarioId, OrigenCambio.App, ahora)
        );
        await GuardarAsync(lote, cancelacion);
        return ARecepcion(entrega);
    }

    /// <summary>También lo usa el detalle del lote, para no repetir el mapeo.</summary>
    public static RecepcionDto ARecepcion(Entrega e) =>
        new(
            e.Id,
            e.LoteId,
            e.CentroId,
            e.PesoRecibidoKg ?? 0,
            e.PesoAceptadoKg ?? 0,
            e.PesoRechazadoKg ?? 0,
            e.MotivoRechazo,
            e.PrecioPorKgAplicado,
            e.RecibidoEn!.Value
        );

    /// <summary>Guarda; si otra petición cambió el lote antes, 409 con el estado que tiene ahora.</summary>
    private async Task GuardarAsync(Lote lote, CancellationToken cancelacion)
    {
        if (!await lotes.GuardarCambiosAsync(cancelacion))
        {
            var actual = await lotes.BuscarAsync(lote.Id, cancelacion);
            throw TransicionesLote.TransicionInvalida(actual?.Estado ?? lote.Estado);
        }
    }

    /// <summary>Dentro de numeric(10,2): no negativo, bajo el máximo y con 2 decimales como mucho.</summary>
    private static bool EsPesoValido(decimal valor, bool permiteCero) =>
        (permiteCero ? valor >= 0 : valor > 0)
        && valor < ValorMaximo
        && decimal.Round(valor, 2) == valor;

    private static ErrorDeNegocio NoEncontrado() =>
        new(CodigosError.NoEncontrado, StatusCodes.Status404NotFound);

    private static ErrorDeNegocio DatosInvalidos(params string[] campos) =>
        new(CodigosError.DatosInvalidos, StatusCodes.Status400BadRequest, new { campos });

    /// <summary>PostgreSQL guarda microsegundos: así la respuesta de ahora es igual a la que se lee después.</summary>
    private static DateTime EnMicrosegundos(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % 10, fecha.Kind);
}
