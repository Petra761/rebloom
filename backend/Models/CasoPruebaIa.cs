namespace Rebloom.Api.Models;

/// <summary>Foto real etiquetada por una persona para evaluar la IA (tabla <c>casos_prueba_ia</c>).</summary>
public class CasoPruebaIa
{
    public int Id { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string MaterialReal { get; set; } = string.Empty;
    public bool ContaminadoReal { get; set; }
    public string EtiquetadoPor { get; set; } = string.Empty;
    public string? Notas { get; set; }
    public DateTime CreadoEn { get; set; }
}
