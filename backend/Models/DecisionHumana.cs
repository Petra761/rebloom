using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Qué hizo la persona con la propuesta de la IA (enum <c>decision_humana</c>).</summary>
public enum DecisionHumana
{
    Aceptada,
    Corregida,
    Descartada,
}
