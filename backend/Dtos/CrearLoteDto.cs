using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Entrada de <c>POST /api/lotes</c>. El id lo crea el celular y puede llegar desde la cola sin conexión.
/// <c>Material</c> y <c>Contaminacion</c> son lo confirmado por el negocio; los códigos los valida el servicio.
/// </summary>
public record CrearLoteDto(
    [Required] Guid? Id,
    [Required] Guid? FotoId,
    Guid? ClasificacionId,
    [Required] string Material,
    [Required] string Contaminacion,
    [StringLength(1000)] string? Descripcion,
    [Required] CantidadDto Cantidad,
    decimal? KgDeclarados,
    [Required] UbicacionDto Ubicacion
);
