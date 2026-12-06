using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Api.Services;

public class LoteService(
    ILoteRepository lotes,
    IFotoRepository fotos,
    IClasificacionRepository clasificaciones,
    IMaterialRepository materiales,
    IOrganizacionRepository organizaciones,
    IPrecioRepository precios,
    IVencimientoReservas vencimiento,
    TimeProvider reloj
) : ILoteService
{
    public const int MaximoLista = 100;
    public const double RadioPorDefectoKm = 5;
    public const double RadioMaximoKm = 50;

    /// <summary>Límite de numeric(10,2) en cantidad y peso.</summary>
    private const decimal ValorMaximo = 100_000_000m;

    public async Task<LoteDetalleDto> CrearAsync(
        Guid usuarioId,
        CrearLoteDto datos,
        CancellationToken cancelacion
    )
    {
        var contaminacion = CodigosIa.AContaminacion(datos.Contaminacion);
        var unidad = CodigosLote.AUnidad(datos.Cantidad.Unidad);
        var campos = new List<string>();
        if (!await materiales.ExisteAsync(datos.Material, cancelacion))
        {
            campos.Add("material");
        }
        if (contaminacion is null)
        {
            campos.Add("contaminacion");
        }
        if (unidad is null)
        {
            campos.Add("cantidad.unidad");
        }
        if (datos.Cantidad.Valor is not (> 0 and < ValorMaximo))
        {
            campos.Add("cantidad.valor");
        }
        if (datos.KgDeclarados is { } kg && kg is not (> 0 and < ValorMaximo))
        {
            campos.Add("kgDeclarados");
        }
        if (campos.Count > 0)
        {
            throw DatosInvalidos([.. campos]);
        }

        var id = datos.Id!.Value;
        var existente = await lotes.BuscarAsync(id, cancelacion);
        if (existente is not null)
        {
            return await MismoLoteDelUsuarioAsync(existente, usuarioId, cancelacion);
        }

        var negocioId = await organizaciones.BuscarNegocioDeAsync(usuarioId, cancelacion)
            ?? throw new ErrorDeNegocio(CodigosError.SinPermiso, StatusCodes.Status403Forbidden);

        // Una foto o clasificación ajena se trata como inexistente, para no revelar que existe.
        var fotoId = datos.FotoId!.Value;
        var foto = await fotos.BuscarAsync(fotoId, cancelacion);
        if (foto is null || foto.Oculta || foto.UsuarioId != usuarioId)
        {
            throw NoEncontrado();
        }

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        ClasificacionIa? clasificacion = null;
        if (datos.ClasificacionId is { } clasificacionId)
        {
            clasificacion = await clasificaciones.BuscarAsync(clasificacionId, cancelacion);
            if (clasificacion is null || clasificacion.SolicitadoPor != usuarioId)
            {
                throw NoEncontrado();
            }
            var otraFoto = clasificacion.FotoId is { } f && f != fotoId;
            if (otraFoto || clasificacion.Decision is not null)
            {
                throw DatosInvalidos("clasificacionId");
            }
            // "corregida" exige otro material (CHECK ck_clasificaciones_corregida).
            clasificacion.Decision =
                clasificacion.MaterialPropuesto == datos.Material
                    ? DecisionHumana.Aceptada
                    : DecisionHumana.Corregida;
            clasificacion.MaterialConfirmado = datos.Material;
            clasificacion.DecididoPor = usuarioId;
            clasificacion.DecididoEn = ahora;
        }

        var lat = datos.Ubicacion.Lat!.Value;
        var lng = datos.Ubicacion.Lng!.Value;
        var lote = new Lote
        {
            Id = id,
            OrganizacionId = negocioId,
            CreadoPor = usuarioId,
            FotoId = fotoId,
            ClasificacionId = clasificacion?.Id,
            Clasificacion = clasificacion,
            Estado = EstadoLote.Published,
            MaterialCodigo = datos.Material,
            Contaminacion = contaminacion!.Value,
            Descripcion = string.IsNullOrWhiteSpace(datos.Descripcion)
                ? null
                : datos.Descripcion.Trim(),
            RecomendacionPreparacion = clasificacion?.Recomendacion,
            MetodoPublicacion = clasificacion is null
                ? MetodoPublicacion.SinIa
                : MetodoPublicacion.ConIa,
            CantidadDeclarada = datos.Cantidad.Valor!.Value,
            UnidadDeclarada = unidad!.Value,
            PesoDeclaradoKg = datos.KgDeclarados,
            LatitudAprox = UbicacionAproximada.Redondear(lat),
            LongitudAprox = UbicacionAproximada.Redondear(lng),
            PublicadoEn = ahora,
            CreadoEn = ahora,
            ActualizadoEn = ahora,
            Ubicacion = new UbicacionLote
            {
                LoteId = id,
                Latitud = Math.Round(lat, 6),
                Longitud = Math.Round(lng, 6),
            },
        };
        var historial = TransicionesLote.RegistrarPublicacion(lote, usuarioId, ahora);
        if (await lotes.AgregarAsync(lote, historial, cancelacion))
        {
            return await ADetalleAsync(lote, usuarioId, cancelacion);
        }

        // Otra petición con el mismo id ganó la carrera: se responde según de quién sea.
        var ganador = await lotes.BuscarAsync(id, cancelacion)
            ?? throw new InvalidOperationException($"El lote {id} chocó pero no existe");
        return await MismoLoteDelUsuarioAsync(ganador, usuarioId, cancelacion);
    }

    public async Task<IReadOnlyList<LoteResumenDto>> ListarDisponiblesAsync(
        FiltroLotesDto filtro,
        CancellationToken cancelacion
    )
    {
        var material = string.IsNullOrWhiteSpace(filtro.Material) ? null : filtro.Material.Trim();
        var radio = filtro.RadioKm ?? RadioPorDefectoKm;
        var campos = new List<string>();
        if (material is not null && !await materiales.ExisteAsync(material, cancelacion))
        {
            campos.Add("material");
        }
        if (filtro.Lat is null != filtro.Lng is null)
        {
            campos.AddRange(["lat", "lng"]);
        }
        if (filtro.Lat is < -90 or > 90)
        {
            campos.Add("lat");
        }
        if (filtro.Lng is < -180 or > 180)
        {
            campos.Add("lng");
        }
        if (radio is not (> 0 and <= RadioMaximoKm))
        {
            campos.Add("radioKm");
        }
        if (campos.Count > 0)
        {
            throw DatosInvalidos([.. campos.Distinct()]);
        }

        await vencimiento.VencerAsync(null, cancelacion);

        var centro =
            filtro.Lat is { } lat && filtro.Lng is { } lng ? (lat, lng) : ((decimal, decimal)?)null;
        var caja = centro is { } c
            ? Distancia.Caja(c.Item1, c.Item2, radio)
            : ((decimal, decimal, decimal, decimal)?)null;
        var candidatos = await lotes.ListarPublicadosAsync(material, caja, cancelacion);

        var elegidos = candidatos
            .Select(l =>
                (
                    Lote: l,
                    Km: centro is { } p
                        ? Distancia.Km(p.Item1, p.Item2, l.LatitudAprox, l.LongitudAprox)
                        : (double?)null
                )
            )
            .Where(x => x.Km is null || x.Km <= radio)
            .Take(MaximoLista)
            .ToList();
        var mejores = await MejoresPreciosAsync(elegidos.Select(x => x.Lote), cancelacion);
        return elegidos
            .Select(x => AResumen(x.Lote, mejores, x.Km is { } km ? Math.Round(km, 2) : null))
            .ToList();
    }

    public async Task<IReadOnlyList<LoteResumenDto>> ListarMiosAsync(
        Guid usuarioId,
        RolUsuario? rol,
        CancellationToken cancelacion
    )
    {
        await vencimiento.VencerAsync(null, cancelacion);
        var lista = rol switch
        {
            RolUsuario.Generator => await lotes.ListarDeCreadorAsync(
                usuarioId,
                MaximoLista,
                cancelacion
            ),
            RolUsuario.Recycler => await lotes.ListarReservadosPorAsync(
                usuarioId,
                MaximoLista,
                cancelacion
            ),
            _ => throw new ErrorDeNegocio(CodigosError.SinPermiso, StatusCodes.Status403Forbidden),
        };
        var mejores = await MejoresPreciosAsync(lista, cancelacion);
        return lista.Select(l => AResumen(l, mejores, null)).ToList();
    }

    public async Task<IReadOnlyList<LoteResumenDto>> ListarEntregadosAMiCentroAsync(
        Guid usuarioId,
        CancellationToken cancelacion
    )
    {
        var centro = await organizaciones.BuscarCentroDeAsync(usuarioId, cancelacion)
            ?? throw new ErrorDeNegocio(CodigosError.SinPermiso, StatusCodes.Status403Forbidden);
        var lista = await lotes.ListarEntregadosACentroAsync(centro.Id, MaximoLista, cancelacion);
        var mejores = await MejoresPreciosAsync(lista, cancelacion);
        return lista.Select(l => AResumen(l, mejores, null)).ToList();
    }

    public async Task<LoteDetalleDto> ObtenerAsync(
        Guid id,
        Guid usuarioId,
        RolUsuario? rol,
        CancellationToken cancelacion
    )
    {
        await vencimiento.VencerAsync(id, cancelacion);
        var lote = await lotes.BuscarAsync(id, cancelacion);
        if (lote is null || !await PuedeVerAsync(lote, usuarioId, rol, cancelacion))
        {
            throw NoEncontrado();
        }
        return await ADetalleAsync(lote, usuarioId, cancelacion);
    }

    public async Task<LoteDetalleDto> CerrarAsync(
        Guid id,
        Guid usuarioId,
        CancellationToken cancelacion
    )
    {
        await vencimiento.VencerAsync(id, cancelacion);
        var lote = await lotes.BuscarAsync(id, cancelacion);
        if (lote is null || lote.CreadoPor != usuarioId)
        {
            throw NoEncontrado();
        }

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        lotes.AgregarHistorial(
            TransicionesLote.Aplicar(lote, AccionLote.Retirar, usuarioId, OrigenCambio.App, ahora)
        );
        if (!await lotes.GuardarCambiosAsync(cancelacion))
        {
            // Otra petición cambió el lote antes: se informa el estado que tiene ahora.
            var actual = await lotes.BuscarAsync(id, cancelacion);
            throw TransicionesLote.TransicionInvalida(actual?.Estado ?? lote.Estado);
        }
        return await ADetalleAsync(lote, usuarioId, cancelacion);
    }

    /// <summary>El id del lote lo crea el celular: si ya es de otro usuario, la clave está en uso.</summary>
    private Task<LoteDetalleDto> MismoLoteDelUsuarioAsync(
        Lote lote,
        Guid usuarioId,
        CancellationToken cancelacion
    ) =>
        lote.CreadoPor == usuarioId
            ? ADetalleAsync(lote, usuarioId, cancelacion)
            : throw new ErrorDeNegocio(CodigosError.ClaveEnUso, StatusCodes.Status409Conflict);

    /// <summary>
    /// Dueño: siempre. Reciclador: si está PUBLISHED o tiene una reserva suya CONFIRMED o COMPLETED.
    /// Centro: si el lote se entregó a un centro del que es miembro.
    /// </summary>
    private async Task<bool> PuedeVerAsync(
        Lote lote,
        Guid usuarioId,
        RolUsuario? rol,
        CancellationToken cancelacion
    ) =>
        rol switch
        {
            RolUsuario.Generator => lote.CreadoPor == usuarioId,
            RolUsuario.Recycler => lote.Estado == EstadoLote.Published
                || lote.Reservas.Any(r =>
                    r.RecicladorId == usuarioId
                    && r.Estado is EstadoReserva.Confirmed or EstadoReserva.Completed
                ),
            RolUsuario.CollectionCenter => lote.Entrega is { } entrega
                && await organizaciones.EsMiembroAsync(usuarioId, entrega.CentroId, cancelacion),
            _ => false,
        };

    private async Task<LoteDetalleDto> ADetalleAsync(
        Lote lote,
        Guid usuarioId,
        CancellationToken cancelacion
    )
    {
        var esDueno = lote.CreadoPor == usuarioId;
        var reserva = lote.Reservas.FirstOrDefault(r => r.Estado == EstadoReserva.Confirmed);
        var vePrivado = esDueno || reserva?.RecicladorId == usuarioId;
        var mejores = await MejoresPreciosAsync([lote], cancelacion);
        var resumen = AResumen(lote, mejores, null);

        return new LoteDetalleDto(
            resumen.Id,
            resumen.Estado,
            resumen.Material,
            resumen.Contaminacion,
            resumen.FotoUrl,
            resumen.Cantidad,
            resumen.KgDeclarados,
            resumen.ValorEstimado,
            resumen.UbicacionAproximada,
            resumen.DistanciaKm,
            resumen.PublicadoEn,
            lote.Descripcion,
            vePrivado && lote.Ubicacion is { } u ? new UbicacionDto(u.Latitud, u.Longitud) : null,
            vePrivado && reserva is not null ? ReservaService.ADto(reserva) : null,
            lote.Entrega is { RecibidoEn: not null } entrega
                ? OperacionLoteService.ARecepcion(entrega)
                : null,
            esDueno && lote.Clasificacion is { } c ? ClasificacionService.ADto(c) : null,
            lote.Version
        );
    }

    private Task<Dictionary<string, PrecioCentro>> MejoresPreciosAsync(
        IEnumerable<Lote> lista,
        CancellationToken cancelacion
    ) =>
        precios.MejoresVigentesAsync(
            lista
                .Where(l => l.PesoDeclaradoKg is not null)
                .Select(l => l.MaterialCodigo)
                .Distinct()
                .ToList(),
            cancelacion
        );

    private static LoteResumenDto AResumen(
        Lote lote,
        Dictionary<string, PrecioCentro> mejores,
        double? distanciaKm
    ) =>
        new(
            lote.Id,
            CodigosLote.DeEstado(lote.Estado),
            lote.MaterialCodigo,
            CodigosIa.DeContaminacion(lote.Contaminacion)!,
            $"/api/lotes/fotos/{lote.FotoId}",
            new CantidadDto(lote.CantidadDeclarada, CodigosLote.DeUnidad(lote.UnidadDeclarada)),
            lote.PesoDeclaradoKg,
            ValorEstimado(lote, mejores),
            new UbicacionAproximadaDto(
                lote.LatitudAprox,
                lote.LongitudAprox,
                UbicacionAproximada.RadioMetros
            ),
            distanciaKm,
            lote.PublicadoEn
        );

    /// <summary>kgDeclarados × mejor precio vigente del material; null sin kg o sin precio.</summary>
    private static ValorEstimadoDto? ValorEstimado(
        Lote lote,
        Dictionary<string, PrecioCentro> mejores
    ) =>
        lote.PesoDeclaradoKg is { } kg && mejores.TryGetValue(lote.MaterialCodigo, out var precio)
            ? new ValorEstimadoDto(
                Math.Round(kg * precio.PrecioPorKg, 2, MidpointRounding.AwayFromZero),
                precio.PrecioPorKg,
                precio.CentroId,
                precio.EsDatoPrueba
            )
            : null;

    private static ErrorDeNegocio NoEncontrado() =>
        new(CodigosError.NoEncontrado, StatusCodes.Status404NotFound);

    private static ErrorDeNegocio DatosInvalidos(params string[] campos) =>
        new(CodigosError.DatosInvalidos, StatusCodes.Status400BadRequest, new { campos });

    /// <summary>PostgreSQL guarda microsegundos: así la respuesta de ahora es igual a la que se lee después.</summary>
    private static DateTime EnMicrosegundos(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % 10, fecha.Kind);
}
