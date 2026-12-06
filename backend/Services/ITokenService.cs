using Rebloom.Api.Models;

namespace Rebloom.Api.Services;

/// <summary>Emite el JWT de la sesión.</summary>
public interface ITokenService
{
    /// <summary>
    /// Firma un token con los claims <c>sub</c>, <c>rol</c>, <c>idioma</c> y, si es un centro,
    /// <c>centroId</c>. Devuelve el token y cuándo vence (UTC).
    /// </summary>
    (string Token, DateTime ExpiraEn) Emitir(Usuario usuario, Guid? centroId);
}
