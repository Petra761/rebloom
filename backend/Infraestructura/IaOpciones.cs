namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Configuración de la IA del producto, leída de <c>IA_PROVEEDOR</c> e
/// <c>IA_TIEMPO_LIMITE_SEGUNDOS</c> (ver <c>backend/.env.example</c>).
/// </summary>
public class IaOpciones
{
    public const int SegundosPorDefecto = 15;

    /// <summary>Clave del clasificador registrado, en minúsculas. Vacía = sin proveedor (503).</summary>
    public string Proveedor { get; set; } = string.Empty;

    public TimeSpan TiempoLimite { get; set; } = TimeSpan.FromSeconds(SegundosPorDefecto);

    public static IaOpciones Leer(IConfiguration configuracion)
    {
        var segundos = int.TryParse(configuracion["IA_TIEMPO_LIMITE_SEGUNDOS"], out var valor)
            ? valor
            : SegundosPorDefecto;
        if (segundos <= 0)
        {
            throw new InvalidOperationException(
                "IA_TIEMPO_LIMITE_SEGUNDOS debe ser mayor que 0. Revisa backend/.env."
            );
        }

        return new IaOpciones
        {
            Proveedor = (configuracion["IA_PROVEEDOR"] ?? string.Empty).Trim().ToLowerInvariant(),
            TiempoLimite = TimeSpan.FromSeconds(segundos),
        };
    }
}
