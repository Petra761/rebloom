using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Entrada de <c>POST /api/lotes/{id}/recogida</c>. <c>Reporte</c> es <c>NOT_AVAILABLE</c>,
/// <c>CONTENT_MISMATCH</c> o null; lo valida el servicio.
/// </summary>
public record RegistrarRecogidaDto(
    decimal? KgRecogidos,
    string? Reporte,
    [StringLength(1000)] string? Nota
);
