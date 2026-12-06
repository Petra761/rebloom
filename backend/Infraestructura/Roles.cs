namespace Rebloom.Api.Infraestructura;

/// <summary>Roles del contrato. Es el valor del claim <c>rol</c> del token.</summary>
public static class Roles
{
    public const string Generador = "GENERATOR";
    public const string Reciclador = "RECYCLER";
    public const string Centro = "COLLECTION_CENTER";
    public const string Admin = "ADMIN";
}
