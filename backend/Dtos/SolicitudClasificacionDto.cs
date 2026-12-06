using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Entrada de <c>POST /api/ia/clasificaciones</c>: <c>{ "fotoId"?, "descripcion"?, "idioma" }</c>.
/// Debe venir al menos uno de los dos primeros; lo comprueba el servicio.
/// </summary>
public record SolicitudClasificacionDto(
    Guid? FotoId,
    [StringLength(1000)] string? Descripcion,
    [Required] string Idioma
);
