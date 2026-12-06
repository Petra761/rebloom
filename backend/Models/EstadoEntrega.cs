using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Estado de la entrega en el centro (enum <c>estado_entrega</c>).</summary>
public enum EstadoEntrega
{
    Entregada,
    Recibida,
    RechazadaParcial,
}
