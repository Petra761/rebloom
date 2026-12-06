using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Coordenadas en grados: <c>{ "lat": -17.76, "lng": -63.19 }</c>.</summary>
public record UbicacionDto(
    [Required, Range(-90.0, 90.0)] decimal? Lat,
    [Required, Range(-180.0, 180.0)] decimal? Lng
);
