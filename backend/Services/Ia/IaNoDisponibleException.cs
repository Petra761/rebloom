namespace Rebloom.Api.Services.Ia;

/// <summary>
/// El proveedor no puede responder: sin cuota, sin clave o caído. El servicio la convierte
/// en <c>503 ia_no_disponible</c> y no guarda nada; el frontend pasa al formulario manual.
/// </summary>
public class IaNoDisponibleException(string mensaje, Exception? interna = null)
    : Exception(mensaje, interna);
