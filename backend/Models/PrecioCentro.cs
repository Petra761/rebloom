namespace Rebloom.Api.Models;

/// <summary>
/// Precio por kg de un centro (tabla <c>precios_centro</c>). Histórico: un solo vigente
/// por centro y material (<see cref="VigenteHasta"/> en null).
/// </summary>
public class PrecioCentro
{
    public long Id { get; set; }
    public Guid CentroId { get; set; }
    public string MaterialCodigo { get; set; } = string.Empty;
    public decimal PrecioPorKg { get; set; }
    public string Moneda { get; set; } = "BOB";
    public string CalidadRequerida { get; set; } = string.Empty;
    public decimal CantidadMinimaKg { get; set; }
    public string Fuente { get; set; } = string.Empty;
    public DateTime VigenteDesde { get; set; }
    public DateTime? VigenteHasta { get; set; }
    public Guid PublicadoPor { get; set; }
    public bool EsDatoPrueba { get; set; }

    /// <summary>actualizadoEn en la API.</summary>
    public DateTime CreadoEn { get; set; }

    public Organizacion? Centro { get; set; }
}
