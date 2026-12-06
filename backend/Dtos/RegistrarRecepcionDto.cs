using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Entrada de <c>POST /api/lotes/{id}/recepcion</c>. Si hay kg rechazados, <c>MotivoRechazo</c>
/// es obligatorio; sin <c>PrecioPorKgAplicado</c> se usa el precio vigente del centro.
/// </summary>
public record RegistrarRecepcionDto(
    [Required] decimal? KgRecibidos,
    [Required] decimal? KgAceptados,
    [StringLength(1000)] string? MotivoRechazo,
    decimal? PrecioPorKgAplicado
);
