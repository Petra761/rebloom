namespace Rebloom.Api.Dtos;

/// <summary>Precio vigente de un centro para un material, en bolivianos por kg.</summary>
public record PrecioDto(
    Guid CentroId,
    string CentroNombre,
    string Material,
    decimal PrecioPorKg,
    string CalidadRequerida,
    decimal CantidadMinimaKg,
    string Fuente,
    DateTime ActualizadoEn,
    bool EsDemo
);
