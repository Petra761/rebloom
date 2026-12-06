namespace Rebloom.Api.Models;

/// <summary>
/// Negocio generador o centro de acopio (tabla <c>organizaciones</c>).
/// Para un centro, su id es el <c>centroId</c> de la API.
/// </summary>
public class Organizacion
{
    public Guid Id { get; set; }
    public TipoOrganizacion Tipo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public short? ZonaId { get; set; }
    public string? HorarioAtencion { get; set; }
    public bool Verificada { get; set; }
    public Guid? VerificadaPor { get; set; }
    public DateTime? VerificadaEn { get; set; }
    public bool EsDatoPrueba { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }

    public Zona? Zona { get; set; }
    public List<MiembroOrganizacion> Miembros { get; set; } = [];
}
