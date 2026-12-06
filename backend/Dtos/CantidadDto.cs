using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Cantidad declarada: <c>{ "valor": 8, "unidad": "BOX" }</c>. La unidad es un código del contrato.</summary>
public record CantidadDto([Required] decimal? Valor, [Required] string Unidad);
