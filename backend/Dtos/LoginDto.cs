using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Entrada de <c>POST /api/auth/login</c>.</summary>
public record LoginDto([Required] string Email, [Required] string Contrasena);
