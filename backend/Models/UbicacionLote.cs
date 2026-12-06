namespace Rebloom.Api.Models;

/// <summary>
/// Ubicación exacta del lote (tabla <c>ubicaciones_lote</c>). Solo la ven el dueño
/// y el reciclador con la reserva CONFIRMED.
/// </summary>
public class UbicacionLote
{
    public Guid LoteId { get; set; }
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
    public string? Referencia { get; set; }
}
