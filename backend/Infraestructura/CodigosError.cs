namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Códigos de error estables que el frontend traduce (contrato, sección "Errores").
/// Si se agrega uno nuevo, hay que avisar para sumarlo a los archivos de idioma.
/// </summary>
public static class CodigosError
{
    public const string DatosInvalidos = "datos_invalidos";
    public const string FotoInvalida = "foto_invalida";
    public const string NoAutenticado = "no_autenticado";
    public const string CredencialesInvalidas = "credenciales_invalidas";
    public const string SinPermiso = "sin_permiso";
    public const string NoEncontrado = "no_encontrado";
    public const string EmailEnUso = "email_en_uso";
    public const string LoteNoDisponible = "lote_no_disponible";
    public const string TransicionInvalida = "transicion_invalida";
    public const string ClaveEnUso = "clave_en_uso";
    public const string FotoMuyGrande = "foto_muy_grande";
    public const string FormatoNoSoportado = "formato_no_soportado";
    public const string IaNoDisponible = "ia_no_disponible";
    public const string AudioMuyGrande = "audio_muy_grande";

    /// <summary>Fallo inesperado del servidor (5xx). El frontend reintenta la acción.</summary>
    public const string ErrorInterno = "error_interno";
}
