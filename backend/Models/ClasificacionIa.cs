namespace Rebloom.Api.Models;

/// <summary>
/// Propuesta de la IA sobre una foto o un texto (tabla <c>clasificaciones_ia</c>).
/// La decisión de la persona se completa al publicar el lote.
/// </summary>
public class ClasificacionIa
{
    public Guid Id { get; set; }
    public Guid SolicitadoPor { get; set; }
    public Guid? FotoId { get; set; }
    public TipoEntradaIa TipoEntrada { get; set; }
    public string? TextoEntrada { get; set; }
    public Idioma IdiomaSolicitud { get; set; }
    public ResultadoIa Resultado { get; set; }

    /// <summary>UNKNOWN si el resultado no es OK.</summary>
    public string MaterialPropuesto { get; set; } = "UNKNOWN";
    public Contaminacion? Contaminacion { get; set; }
    public decimal? Confianza { get; set; }
    public string? EstadoVisual { get; set; }
    public List<string> Observaciones { get; set; } = [];
    public string? Recomendacion { get; set; }
    public string ProveedorModelo { get; set; } = string.Empty;

    /// <summary>Respuesta del proveedor en JSON, para auditar.</summary>
    public string? RespuestaCruda { get; set; }
    public int? LatenciaMs { get; set; }
    public DecisionHumana? Decision { get; set; }
    public string? MaterialConfirmado { get; set; }
    public Guid? DecididoPor { get; set; }
    public DateTime? DecididoEn { get; set; }
    public DateTime CreadoEn { get; set; }
}
