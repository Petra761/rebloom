using Rebloom.Api.Services.Ia;

namespace Rebloom.Tests.BaseDatos;

/// <summary>Clasificador que hace lo que diga cada prueba (fallar, tardar o devolver algo inválido).</summary>
public class ClasificadorDePrueba(
    Func<EntradaClasificacion, CancellationToken, Task<ResultadoClasificacion>> responder
) : IClasificadorMateriales
{
    public const string Nombre = "prueba";

    public Task<ResultadoClasificacion> ClasificarAsync(
        EntradaClasificacion entrada,
        CancellationToken cancelacion
    ) => responder(entrada, cancelacion);
}
