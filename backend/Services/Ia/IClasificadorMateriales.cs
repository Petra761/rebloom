namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Clasifica el material de una foto o una descripción. Archivo compartido entre Arnold y Kevin:
/// se cambia de acuerdo entre los dos.
/// </summary>
/// <remarks>
/// Cada implementación se registra en <c>Program.cs</c> con una clave
/// (<c>AddKeyedScoped&lt;IClasificadorMateriales, X&gt;("nombre")</c>) y se elige con
/// <c>IA_PROVEEDOR</c>. Debe respetar el <see cref="CancellationToken"/>, porque el servicio
/// lo cancela al agotarse <c>IA_TIEMPO_LIMITE_SEGUNDOS</c>. Si el proveedor no puede responder,
/// lanza <see cref="IaNoDisponibleException"/>.
/// </remarks>
public interface IClasificadorMateriales
{
    Task<ResultadoClasificacion> ClasificarAsync(
        EntradaClasificacion entrada,
        CancellationToken cancelacion
    );
}
