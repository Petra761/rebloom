using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Rol del usuario; valores del contrato (enum <c>rol_usuario</c>).</summary>
public enum RolUsuario
{
    [PgName("GENERATOR")]
    Generator,

    [PgName("RECYCLER")]
    Recycler,

    [PgName("COLLECTION_CENTER")]
    CollectionCenter,

    [PgName("ADMIN")]
    Admin,
}
