namespace Rebloom.Api.Models;

/// <summary>Reserva de 30 minutos de un lote (tabla <c>reservas</c>). Máximo una CONFIRMED por lote.</summary>
public class Reserva
{
    public Guid Id { get; set; }
    public Guid LoteId { get; set; }
    public Guid RecicladorId { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Confirmed;

    /// <summary>creadaEn en la API.</summary>
    public DateTime ConfirmadaEn { get; set; }
    public DateTime ExpiraEn { get; set; }
    public DateTime? FinalizadaEn { get; set; }
    public string? MotivoCancelacion { get; set; }

    public Lote? Lote { get; set; }
    public Recogida? Recogida { get; set; }
}
