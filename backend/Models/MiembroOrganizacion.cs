namespace Rebloom.Api.Models;

/// <summary>Qué usuario actúa en nombre de qué organización (tabla <c>miembros_organizacion</c>).</summary>
public class MiembroOrganizacion
{
    public Guid OrganizacionId { get; set; }
    public Guid UsuarioId { get; set; }
    public bool EsResponsable { get; set; }
    public DateTime CreadoEn { get; set; }

    public Organizacion? Organizacion { get; set; }
    public Usuario? Usuario { get; set; }
}
