using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;

namespace Rebloom.Api.Services;

public class TokenService(JwtOpciones opciones, TimeProvider reloj) : ITokenService
{
    private readonly JsonWebTokenHandler manejador = new();

    public (string Token, DateTime ExpiraEn) Emitir(Usuario usuario, Guid? centroId)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var expiraEn = ahora.AddHours(opciones.Horas);

        var claims = new Dictionary<string, object>
        {
            ["sub"] = usuario.Id.ToString(),
            ["rol"] = Roles.DeRol(usuario.Rol),
            ["idioma"] = Idiomas.DeIdioma(usuario.IdiomaPreferido),
        };
        if (centroId is not null)
        {
            claims["centroId"] = centroId.Value.ToString();
        }

        var token = manejador.CreateToken(
            new SecurityTokenDescriptor
            {
                Issuer = opciones.Emisor,
                IssuedAt = ahora,
                NotBefore = ahora,
                Expires = expiraEn,
                Claims = claims,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opciones.Clave)),
                    SecurityAlgorithms.HmacSha256
                ),
            }
        );
        return (token, expiraEn);
    }
}
