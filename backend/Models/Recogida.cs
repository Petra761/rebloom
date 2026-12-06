namespace Rebloom.Api.Models;

/// <summary>Retiro del material (tabla <c>recogidas</c>). Nace de una reserva (1 a 1).</summary>
public class Recogida
{
    public Guid Id { get; set; }
    public Guid ReservaId { get; set; }
    public Guid LoteId { get; set; }
    public Guid RecicladorId { get; set; }

    /// <summary>kgRecogidos.</summary>
    public decimal? PesoRecogidoKg { get; set; }

    /// <summary>true = pesado con balanza.</summary>
    public bool PesoFueMedido { get; set; }
    public string? Notas { get; set; }
    public DateTime RecogidoEn { get; set; }
    public DateTime SincronizadoEn { get; set; }

    public Reserva? Reserva { get; set; }
}
