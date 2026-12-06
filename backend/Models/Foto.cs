namespace Rebloom.Api.Models;

/// <summary>JPEG subido antes del lote (tabla <c>fotos</c>). El id lo crea el celular.</summary>
public class Foto
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public byte[] Contenido { get; set; } = [];
    public string MimeType { get; set; } = "image/jpeg";
    public int Bytes { get; set; }

    /// <summary>Ocultada por moderación: no se sirve.</summary>
    public bool Oculta { get; set; }
    public DateTime CapturadaEn { get; set; }
    public DateTime RecibidaEn { get; set; }
}
