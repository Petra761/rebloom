namespace Rebloom.Api.Dtos;

/// <summary>Respuesta de <c>POST /api/lotes/fotos</c>: <c>{ "id", "recibidaEn" }</c>.</summary>
public record FotoRecibidaDto(Guid Id, DateTime RecibidaEn);
