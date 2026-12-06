using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Entrada de <c>POST /api/auth/registro</c>. <c>Rol</c> es un código del contrato
/// (<c>GENERATOR</c>, <c>RECYCLER</c> o <c>COLLECTION_CENTER</c>) e <c>Idioma</c> es <c>es</c> o <c>en</c>.
/// Un <c>COLLECTION_CENTER</c> envía además <see cref="Centro"/>.
/// </summary>
public record RegistroDto(
    [Required, StringLength(120, MinimumLength = 2)] string Nombre,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Contrasena,
    [Required] string Rol,
    [Required] string Idioma,
    CentroRegistroDto? Centro
);
