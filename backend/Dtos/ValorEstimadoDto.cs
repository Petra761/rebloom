namespace Rebloom.Api.Dtos;

/// <summary>kgDeclarados × mejor precio vigente del material. Es una estimación, no un pago.</summary>
public record ValorEstimadoDto(decimal MontoBs, decimal PrecioPorKg, Guid CentroId, bool EsDemo);
