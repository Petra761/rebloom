namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Configuración de los tokens, leída de <c>JWT_CLAVE</c>, <c>JWT_EMISOR</c> y <c>JWT_HORAS</c>
/// (ver <c>backend/.env.example</c>). La usará también el servicio que emite los tokens.
/// </summary>
public class JwtOpciones
{
    public const int LargoMinimoClave = 32;

    public string Clave { get; set; } = string.Empty;

    public string Emisor { get; set; } = "rebloom";

    public int Horas { get; set; } = 24;

    public static JwtOpciones Leer(IConfiguration configuracion)
    {
        var opciones = new JwtOpciones
        {
            Clave = configuracion["JWT_CLAVE"] ?? string.Empty,
            Emisor = configuracion["JWT_EMISOR"] ?? "rebloom",
            Horas = int.TryParse(configuracion["JWT_HORAS"], out var horas) ? horas : 24,
        };

        if (opciones.Clave.Length < LargoMinimoClave)
        {
            throw new InvalidOperationException(
                $"JWT_CLAVE falta o tiene menos de {LargoMinimoClave} caracteres. Revisa backend/.env (copia de backend/.env.example)."
            );
        }

        return opciones;
    }
}
