namespace Rebloom.Api.Dtos;

/// <summary>
/// Propuesta de la IA (contrato, sección "IA"). <c>Material</c> es <c>UNKNOWN</c> si el resultado
/// no es <c>OK</c>; <c>Confianza</c> es null si el proveedor no la da. Los textos vienen en el idioma pedido.
/// </summary>
public record ClasificacionDto(
    Guid Id,
    Guid? FotoId,
    string Resultado,
    string Material,
    string? Contaminacion,
    string? EstadoVisual,
    decimal? Confianza,
    IReadOnlyList<string> Observaciones,
    string? Recomendacion,
    string Modelo
);
