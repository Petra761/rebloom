using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Entrada de <c>PUT /api/centros/mio/precios/{material}</c>.</summary>
public record ActualizarPrecioDto(
    [Required] decimal? PrecioPorKg,
    [Required, StringLength(500, MinimumLength = 1)] string CalidadRequerida,
    [Required] decimal? CantidadMinimaKg,
    [Required, StringLength(200, MinimumLength = 1)] string Fuente
);
