using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Registro, inicio de sesión y usuario actual.</summary>
public interface IAutenticacionService
{
    Task<SesionDto> RegistrarAsync(RegistroDto datos, CancellationToken cancelacion);

    Task<SesionDto> IniciarSesionAsync(LoginDto datos, CancellationToken cancelacion);

    /// <summary>Usuario del token. Lanza <c>401 no_autenticado</c> si ya no existe.</summary>
    Task<UsuarioDto> ObtenerActualAsync(Guid usuarioId, CancellationToken cancelacion);
}
