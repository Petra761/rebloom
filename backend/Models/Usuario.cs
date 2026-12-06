namespace Rebloom.Api.Models;

/// <summary>Persona que inicia sesión (tabla <c>usuarios</c>). Sin domicilio.</summary>
public class Usuario
{
    public Guid Id { get; set; }
    public RolUsuario Rol { get; set; }
    public string NombreVisible { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Opcional y privado, nunca se publica.</summary>
    public string? Telefono { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public Idioma IdiomaPreferido { get; set; } = Idioma.Es;
    public EstadoUsuario Estado { get; set; } = EstadoUsuario.Activo;
    public short? ZonaId { get; set; }
    public bool EsDatoPrueba { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }

    public List<MiembroOrganizacion> Membresias { get; set; } = [];
}
