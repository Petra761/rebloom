namespace Rebloom.Api.Repositories;

/// <summary>Totales de impacto sobre <c>lotes</c>, <c>reservas</c>, <c>recogidas</c> y <c>entregas</c>.</summary>
public interface IImpactoRepository
{
    /// <summary>
    /// Conteos y kg por separado, de todos los lotes. Los kg aceptados y rechazados y el valor
    /// salen solo de las entregas ya recibidas.
    /// </summary>
    Task<TotalesImpacto> CalcularAsync(CancellationToken cancelacion);
}
