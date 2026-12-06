using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Datos del centro que registra un <c>COLLECTION_CENTER</c>. La zona es opcional.</summary>
public record CentroRegistroDto(
    [Required, StringLength(120, MinimumLength = 2)] string Nombre,
    [StringLength(120)] string? Zona,
    [Required] UbicacionDto Ubicacion
);
