using Microsoft.AspNetCore.Identity;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class AutenticacionService(
    IUsuarioRepository usuarios,
    IZonaRepository zonas,
    IPasswordHasher<Usuario> hasher,
    ITokenService tokens
) : IAutenticacionService
{
    public async Task<SesionDto> RegistrarAsync(RegistroDto datos, CancellationToken cancelacion)
    {
        var rol = Roles.ARol(datos.Rol);
        var idioma = Idiomas.AIdioma(datos.Idioma);
        var campos = new List<string>();
        if (rol is null or RolUsuario.Admin)
        {
            campos.Add("rol");
        }
        if (idioma is null)
        {
            campos.Add("idioma");
        }
        if (rol == RolUsuario.CollectionCenter && datos.Centro is null)
        {
            campos.Add("centro");
        }
        if (campos.Count > 0)
        {
            throw new ErrorDeNegocio(
                CodigosError.DatosInvalidos,
                StatusCodes.Status400BadRequest,
                new { campos }
            );
        }

        var email = datos.Email.Trim();
        if (await usuarios.ExisteEmailAsync(email, cancelacion))
        {
            throw EmailEnUso();
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Rol = rol!.Value,
            NombreVisible = datos.Nombre.Trim(),
            Email = email,
            IdiomaPreferido = idioma!.Value,
        };
        usuario.PasswordHash = hasher.HashPassword(usuario, datos.Contrasena);

        var organizacion = await CrearOrganizacionAsync(usuario, datos.Centro, cancelacion);
        if (!await usuarios.AgregarAsync(usuario, organizacion, cancelacion))
        {
            throw EmailEnUso();
        }

        Guid? centroId =
            organizacion?.Tipo == TipoOrganizacion.CentroAcopio ? organizacion.Id : null;
        return CrearSesion(usuario, centroId);
    }

    public async Task<SesionDto> IniciarSesionAsync(LoginDto datos, CancellationToken cancelacion)
    {
        var usuario = await usuarios.BuscarPorEmailAsync(datos.Email.Trim(), cancelacion);
        if (usuario is null || usuario.Estado != EstadoUsuario.Activo)
        {
            throw CredencialesInvalidas();
        }

        var resultado = hasher.VerifyHashedPassword(
            usuario,
            usuario.PasswordHash,
            datos.Contrasena
        );
        if (resultado == PasswordVerificationResult.Failed)
        {
            throw CredencialesInvalidas();
        }
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = hasher.HashPassword(usuario, datos.Contrasena);
            await usuarios.GuardarCambiosAsync(cancelacion);
        }

        return CrearSesion(usuario, CentroDe(usuario));
    }

    public async Task<UsuarioDto> ObtenerActualAsync(Guid usuarioId, CancellationToken cancelacion)
    {
        var usuario = await usuarios.BuscarPorIdAsync(usuarioId, cancelacion)
            ?? throw new ErrorDeNegocio(
                CodigosError.NoAutenticado,
                StatusCodes.Status401Unauthorized
            );
        return ADto(usuario, CentroDe(usuario));
    }

    /// <summary>
    /// Un negocio tiene su organización con su nombre; un centro, la del centro que registró.
    /// Un reciclador no tiene organización.
    /// </summary>
    private async Task<Organizacion?> CrearOrganizacionAsync(
        Usuario usuario,
        CentroRegistroDto? centro,
        CancellationToken cancelacion
    )
    {
        Organizacion organizacion;
        switch (usuario.Rol)
        {
            case RolUsuario.Generator:
                organizacion = new Organizacion
                {
                    Id = Guid.NewGuid(),
                    Tipo = TipoOrganizacion.Negocio,
                    Nombre = usuario.NombreVisible,
                };
                break;
            case RolUsuario.CollectionCenter:
                var zona = string.IsNullOrWhiteSpace(centro!.Zona)
                    ? null
                    : await zonas.BuscarActivaPorNombreAsync(centro.Zona, cancelacion);
                organizacion = new Organizacion
                {
                    Id = Guid.NewGuid(),
                    Tipo = TipoOrganizacion.CentroAcopio,
                    Nombre = centro.Nombre.Trim(),
                    Latitud = centro.Ubicacion.Lat,
                    Longitud = centro.Ubicacion.Lng,
                    ZonaId = zona?.Id,
                };
                break;
            default:
                return null;
        }

        organizacion.Miembros.Add(
            new MiembroOrganizacion { UsuarioId = usuario.Id, EsResponsable = true }
        );
        return organizacion;
    }

    private SesionDto CrearSesion(Usuario usuario, Guid? centroId)
    {
        var (token, expiraEn) = tokens.Emitir(usuario, centroId);
        return new SesionDto(token, expiraEn, ADto(usuario, centroId));
    }

    private static Guid? CentroDe(Usuario usuario) =>
        usuario.Rol == RolUsuario.CollectionCenter
            ? usuario
                .Membresias.FirstOrDefault(m =>
                    m.Organizacion?.Tipo == TipoOrganizacion.CentroAcopio
                )
                ?.OrganizacionId
            : null;

    private static UsuarioDto ADto(Usuario usuario, Guid? centroId) =>
        new(
            usuario.Id,
            usuario.NombreVisible,
            Roles.DeRol(usuario.Rol),
            Idiomas.DeIdioma(usuario.IdiomaPreferido),
            centroId
        );

    private static ErrorDeNegocio EmailEnUso() =>
        new(CodigosError.EmailEnUso, StatusCodes.Status409Conflict);

    private static ErrorDeNegocio CredencialesInvalidas() =>
        new(CodigosError.CredencialesInvalidas, StatusCodes.Status401Unauthorized);
}
