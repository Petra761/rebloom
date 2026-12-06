namespace Rebloom.Api.Models;

/// <summary>Barrio o área de trabajo (tabla <c>zonas</c>).</summary>
public class Zona
{
    public short Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public bool EsPiloto { get; set; }
    public bool Activa { get; set; } = true;
}
