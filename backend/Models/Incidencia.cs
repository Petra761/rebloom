namespace Rebloom.Api.Models;

/// <summary>Reporte de un problema con un lote (tabla <c>incidencias</c>).</summary>
public class Incidencia
{
    public Guid Id { get; set; }
    public Guid LoteId { get; set; }
    public Guid? ReservaId { get; set; }
    public Guid ReportadoPor { get; set; }
    public TipoIncidencia Tipo { get; set; }
    public string? Descripcion { get; set; }
    public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Abierta;
    public Guid? ResueltaPor { get; set; }
    public string? Resolucion { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime? ResueltaEn { get; set; }
}
