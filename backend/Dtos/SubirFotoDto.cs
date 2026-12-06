using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>
/// Formulario multipart de <c>POST /api/lotes/fotos</c>. La foto no lleva <c>[Required]</c>:
/// si falta, el servicio responde <c>foto_invalida</c> y no <c>datos_invalidos</c>.
/// </summary>
public class SubirFotoDto
{
    public IFormFile? Foto { get; set; }

    /// <summary>UUID creado en el celular: es el id de la foto.</summary>
    [Required]
    public Guid? IdCliente { get; set; }

    [Required]
    public DateTime? CapturadaEn { get; set; }
}
