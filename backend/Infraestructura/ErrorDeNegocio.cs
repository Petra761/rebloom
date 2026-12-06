namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Error esperado de una regla de negocio. Los servicios la lanzan y
/// <see cref="ManejadorErrores"/> la convierte en ProblemDetails con su <c>codigo</c>.
/// </summary>
/// <example>throw new ErrorDeNegocio(CodigosError.LoteNoDisponible, StatusCodes.Status409Conflict);</example>
public class ErrorDeNegocio(string codigo, int estado, object? detalle = null) : Exception(codigo)
{
    public string Codigo { get; } = codigo;

    public int Estado { get; } = estado;

    /// <summary>Datos extra para el frontend, por ejemplo <c>new { estadoActual = "RESERVED" }</c>.</summary>
    public object? Detalle { get; } = detalle;
}
