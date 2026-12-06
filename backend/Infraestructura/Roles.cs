using Rebloom.Api.Models;

namespace Rebloom.Api.Infraestructura;

/// <summary>Roles del contrato. Es el valor del claim <c>rol</c> del token.</summary>
public static class Roles
{
    public const string Generador = "GENERATOR";
    public const string Reciclador = "RECYCLER";
    public const string Centro = "COLLECTION_CENTER";
    public const string Admin = "ADMIN";

    public static string DeRol(RolUsuario rol) =>
        rol switch
        {
            RolUsuario.Generator => Generador,
            RolUsuario.Recycler => Reciclador,
            RolUsuario.CollectionCenter => Centro,
            RolUsuario.Admin => Admin,
            _ => throw new ArgumentOutOfRangeException(nameof(rol), rol, null),
        };

    /// <summary>Devuelve null si el código no es un rol del contrato.</summary>
    public static RolUsuario? ARol(string? codigo) =>
        codigo switch
        {
            Generador => RolUsuario.Generator,
            Reciclador => RolUsuario.Recycler,
            Centro => RolUsuario.CollectionCenter,
            Admin => RolUsuario.Admin,
            _ => null,
        };
}
