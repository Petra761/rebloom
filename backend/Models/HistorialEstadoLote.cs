namespace Rebloom.Api.Models;

/// <summary>Bitácora de cambios de estado de un lote (tabla <c>historial_estados_lote</c>).</summary>
public class HistorialEstadoLote
{
    public long Id { get; set; }
    public Guid LoteId { get; set; }
    public EstadoLote? EstadoAnterior { get; set; }
    public EstadoLote EstadoNuevo { get; set; }

    /// <summary>null = sistema (por ejemplo, una reserva vencida).</summary>
    public Guid? CambiadoPor { get; set; }
    public OrigenCambio Origen { get; set; }
    public string? Detalle { get; set; }
    public DateTime CreadoEn { get; set; }
}
