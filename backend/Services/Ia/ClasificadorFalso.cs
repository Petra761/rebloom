using System.Text.Json;
using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Clasificador fijo para integrar el frontend antes de tener la IA real
/// (<c>IA_PROVEEDOR=falso</c>). Responde siempre <c>OK / CARDBOARD / NONE</c>, con los textos
/// en el idioma pedido. Los textos simulan lo que redactaría la IA; no son plantillas.
/// </summary>
public class ClasificadorFalso : IClasificadorMateriales
{
    public const string Nombre = "falso";
    public const string Modelo = "falso/fijo";

    public Task<ResultadoClasificacion> ClasificarAsync(
        EntradaClasificacion entrada,
        CancellationToken cancelacion
    )
    {
        var ingles = entrada.Idioma == Idioma.En;
        var estadoVisual = ingles
            ? "Dry, flattened cardboard boxes"
            : "Cajas de cartón secas y aplastadas";
        string[] observaciones = ingles
            ? ["Stacked boxes are visible, with no food residue"]
            : ["Se ven cajas apiladas, sin restos de comida"];
        var recomendacion = ingles
            ? "Keep the boxes dry and folded until pickup"
            : "Mantén las cajas secas y dobladas hasta el retiro";

        var crudo = JsonSerializer.Serialize(
            new
            {
                simulado = true,
                resultado = "OK",
                material = "CARDBOARD",
                contaminacion = "NONE",
                confianza = 0.9m,
            }
        );

        return Task.FromResult(
            new ResultadoClasificacion(
                ResultadoIa.Ok,
                "CARDBOARD",
                Contaminacion.None,
                0.9m,
                estadoVisual,
                observaciones,
                recomendacion,
                Modelo,
                crudo
            )
        );
    }
}
