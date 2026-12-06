namespace Rebloom.Api.Dtos;

/// <summary>Ubicación pública del lote, redondeada a una cuadrícula de unos 200 m.</summary>
public record UbicacionAproximadaDto(decimal Lat, decimal Lng, int RadioMetros);
