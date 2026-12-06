using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Resultado de la clasificación; valores del contrato (enum <c>resultado_ia</c>).</summary>
public enum ResultadoIa
{
    [PgName("OK")]
    Ok,

    [PgName("NEED_NEW_PHOTO")]
    NeedNewPhoto,

    [PgName("UNRECOGNIZED")]
    Unrecognized,
}
