namespace Rebloom.Api.Services.Lotes;

/// <summary>
/// Acciones que cambian el estado de un lote (diagrama del contrato). Se valida por acción,
/// no por estado destino, porque CLOSED se alcanza desde dos estados con significados distintos.
/// </summary>
public enum AccionLote
{
    /// <summary>PUBLISHED a RESERVED (parte 5).</summary>
    Reservar,

    /// <summary>RESERVED a PUBLISHED: la reserva vence o se cancela.</summary>
    LiberarReserva,

    /// <summary>RESERVED a COLLECTED (parte 6).</summary>
    Recoger,

    /// <summary>RESERVED a CLOSED: recogida con reporte NOT_AVAILABLE (parte 6).</summary>
    ReportarNoDisponible,

    /// <summary>COLLECTED a DELIVERED (parte 6).</summary>
    Entregar,

    /// <summary>DELIVERED a RECEIVED: el centro acepta todo (parte 6).</summary>
    RecibirCompleto,

    /// <summary>DELIVERED a PARTIALLY_REJECTED: el centro rechaza una parte (parte 6).</summary>
    RecibirConRechazo,

    /// <summary>PUBLISHED a CLOSED: el negocio retira el lote (parte 4).</summary>
    Retirar,
}
