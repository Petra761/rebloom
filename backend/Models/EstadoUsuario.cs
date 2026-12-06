using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Estado de la cuenta (enum <c>estado_usuario</c>).</summary>
public enum EstadoUsuario
{
    Activo,
    Suspendido,
}
