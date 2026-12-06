namespace Rebloom.Api.Dtos;

/// <summary>Centro de acopio. <c>Ubicacion</c> es null si el centro no tiene coordenadas.</summary>
public record CentroDto(
    Guid Id,
    string Nombre,
    string? Zona,
    UbicacionDto? Ubicacion,
    bool Verificado,
    bool EsDemo
);
