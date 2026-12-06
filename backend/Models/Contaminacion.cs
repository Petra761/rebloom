using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Contaminación observada; valores del contrato (enum <c>contaminacion</c>).</summary>
public enum Contaminacion
{
    [PgName("NONE")]
    None,

    [PgName("POSSIBLE")]
    Possible,

    [PgName("VISIBLE")]
    Visible,
}
