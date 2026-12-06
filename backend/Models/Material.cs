namespace Rebloom.Api.Models;

/// <summary>Catálogo cerrado de materiales (tabla <c>materiales</c>). El texto visible lo traduce el frontend.</summary>
public class Material
{
    /// <summary>PET, CARDBOARD, MIXED, CONTAMINATED o UNKNOWN.</summary>
    public string Codigo { get; set; } = string.Empty;
    public bool EsComerciable { get; set; }
    public bool Activo { get; set; } = true;
    public short Orden { get; set; }
}
