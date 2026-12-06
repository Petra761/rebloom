using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Centros de acopio (contrato, "Centros, precios e impacto").</summary>
public interface ICentroService
{
    Task<IReadOnlyList<CentroDto>> ListarAsync(CancellationToken cancelacion);
}
