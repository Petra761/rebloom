namespace Rebloom.Api.Models;

/// <summary>
/// Entrega en un centro y, después, su recepción (tabla <c>entregas</c>).
/// Los kg aceptados son el indicador principal de impacto.
/// </summary>
public class Entrega
{
    public Guid Id { get; set; }
    public Guid LoteId { get; set; }
    public Guid RecogidaId { get; set; }
    public Guid CentroId { get; set; }
    public Guid RecicladorId { get; set; }
    public EstadoEntrega Estado { get; set; } = EstadoEntrega.Entregada;
    public DateTime EntregadoEn { get; set; }
    public decimal? PesoRecibidoKg { get; set; }
    public decimal? PesoAceptadoKg { get; set; }

    /// <summary>Lo calcula el backend: recibidos − aceptados.</summary>
    public decimal? PesoRechazadoKg { get; set; }
    public string? MotivoRechazo { get; set; }
    public decimal? PrecioPorKgAplicado { get; set; }
    public long? PrecioAplicadoId { get; set; }

    /// <summary>Estimación, no pago garantizado.</summary>
    public decimal? ValorReferencialBob { get; set; }
    public Guid? RecibidoPor { get; set; }
    public DateTime? RecibidoEn { get; set; }

    public Organizacion? Centro { get; set; }
}
