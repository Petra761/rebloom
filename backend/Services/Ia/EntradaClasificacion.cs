using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Lo que recibe el clasificador. Viene al menos uno de los dos: la foto (JPEG) o la descripción.
/// Los textos de la respuesta se redactan en <see cref="Idioma"/>.
/// </summary>
public record EntradaClasificacion(byte[]? Foto, string? Descripcion, Idioma Idioma);
