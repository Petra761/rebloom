namespace Rebloom.Api.Dtos;

/// <summary>
/// Texto de la grabación (contrato, sección "IA"). Puede venir vacío si no se entendió nada.
/// El usuario lo revisa antes de usarlo como <c>descripcion</c> en la clasificación.
/// </summary>
public record TranscripcionDto(string Texto, string Idioma, string Modelo);
