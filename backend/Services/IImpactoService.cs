using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Dashboard de impacto de todas las operaciones.</summary>
public interface IImpactoService
{
    Task<ImpactoDto> CalcularAsync(CancellationToken cancelacion);
}
