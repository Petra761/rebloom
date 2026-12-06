namespace Rebloom.Api.Dtos;

/// <summary>
/// Formulario multipart de <c>POST /api/ia/transcripciones</c>: <c>audio</c> e <c>idioma</c>.
/// Sin <c>[Required]</c>: el servicio valida ambos y responde con todos los campos que fallan.
/// </summary>
public class SolicitudTranscripcionDto
{
    /// <summary>Grabación. El nombre del archivo debe tener extensión (por ejemplo <c>voz.webm</c>).</summary>
    public IFormFile? Audio { get; set; }

    /// <summary><c>es</c> o <c>en</c>: idioma en que se habló.</summary>
    public string? Idioma { get; set; }
}
