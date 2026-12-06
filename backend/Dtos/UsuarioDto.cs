namespace Rebloom.Api.Dtos;

/// <summary>Usuario con sesión. <c>CentroId</c> solo tiene valor para un <c>COLLECTION_CENTER</c>.</summary>
public record UsuarioDto(Guid Id, string Nombre, string Rol, string Idioma, Guid? CentroId);
