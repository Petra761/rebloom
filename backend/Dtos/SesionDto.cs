namespace Rebloom.Api.Dtos;

/// <summary>Respuesta de registro y login: el token, cuándo vence y el usuario.</summary>
public record SesionDto(string Token, DateTime ExpiraEn, UsuarioDto Usuario);
