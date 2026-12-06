namespace Rebloom.Api.Models;

/// <summary>
/// Material que ofrece un negocio (tabla <c>lotes</c>). El id lo crea el celular.
/// Solo guarda la ubicación aproximada; la exacta está en <see cref="UbicacionLote"/>.
/// </summary>
public class Lote
{
    public Guid Id { get; set; }
    public Guid OrganizacionId { get; set; }
    public Guid CreadoPor { get; set; }
    public Guid FotoId { get; set; }
    public Guid? ClasificacionId { get; set; }
    public EstadoLote Estado { get; set; } = EstadoLote.Published;

    /// <summary>Material confirmado por el negocio, no el propuesto por la IA.</summary>
    public string MaterialCodigo { get; set; } = string.Empty;
    public Contaminacion Contaminacion { get; set; }
    public string? Descripcion { get; set; }
    public string? RecomendacionPreparacion { get; set; }
    public MetodoPublicacion MetodoPublicacion { get; set; }
    public decimal CantidadDeclarada { get; set; }
    public UnidadCantidad UnidadDeclarada { get; set; }

    /// <summary>kgDeclarados; null = sin valor estimado.</summary>
    public decimal? PesoDeclaradoKg { get; set; }
    public decimal LatitudAprox { get; set; }
    public decimal LongitudAprox { get; set; }
    public short? ZonaId { get; set; }
    public bool EsDatoPrueba { get; set; }
    public DateTime PublicadoEn { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime? CreadoEnCliente { get; set; }
    public DateTime ActualizadoEn { get; set; }

    /// <summary>Control de concurrencia: se incrementa en cada cambio de estado.</summary>
    public int Version { get; set; } = 1;

    public Organizacion? Organizacion { get; set; }
    public Foto? Foto { get; set; }
    public ClasificacionIa? Clasificacion { get; set; }
    public UbicacionLote? Ubicacion { get; set; }
    public List<Reserva> Reservas { get; set; } = [];
    public Entrega? Entrega { get; set; }
}
