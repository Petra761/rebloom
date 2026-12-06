namespace Rebloom.Api.Dtos;

/// <summary>
/// Detalle de un lote: los campos de <see cref="LoteResumenDto"/> más los del detalle, en un objeto plano.
/// UbicacionExacta y Reserva solo para el dueño y el reciclador con la reserva CONFIRMED;
/// Clasificacion solo para el dueño.
/// </summary>
public record LoteDetalleDto(
    Guid Id,
    string Estado,
    string Material,
    string Contaminacion,
    string FotoUrl,
    CantidadDto Cantidad,
    decimal? KgDeclarados,
    ValorEstimadoDto? ValorEstimado,
    UbicacionAproximadaDto UbicacionAproximada,
    double? DistanciaKm,
    DateTime PublicadoEn,
    string? Descripcion,
    UbicacionDto? UbicacionExacta,
    ReservaDto? Reserva,
    RecepcionDto? Recepcion,
    ClasificacionDto? Clasificacion,
    int Version
);
