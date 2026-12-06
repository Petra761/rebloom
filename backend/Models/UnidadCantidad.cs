using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Unidad de la cantidad declarada; valores del contrato (enum <c>unidad_cantidad</c>).</summary>
public enum UnidadCantidad
{
    [PgName("KG")]
    Kg,

    [PgName("BAG")]
    Bag,

    [PgName("BOX")]
    Box,

    [PgName("SACK")]
    Sack,
}
