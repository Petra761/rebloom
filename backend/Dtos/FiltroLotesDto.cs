namespace Rebloom.Api.Dtos;

/// <summary>Filtros de <c>GET /api/lotes</c>. <c>Lat</c> y <c>Lng</c> van juntos; <c>RadioKm</c> es 5 por defecto.</summary>
public record FiltroLotesDto(string? Material, decimal? Lat, decimal? Lng, double? RadioKm);
