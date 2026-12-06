namespace Rebloom.Api.Models;

/// <summary>Resultado de un caso con IA o sin IA (tabla <c>resultados_prueba_ia</c>).</summary>
public class ResultadoPruebaIa
{
    public int Id { get; set; }
    public int CasoId { get; set; }
    public MetodoPublicacion Metodo { get; set; }
    public string Participante { get; set; } = string.Empty;
    public string? MaterialResultado { get; set; }
    public bool? ContaminadoResultado { get; set; }
    public decimal? Confianza { get; set; }
    public bool UsuarioCorrigio { get; set; }
    public int TiempoPublicacionMs { get; set; }
    public DateTime CreadoEn { get; set; }
}
