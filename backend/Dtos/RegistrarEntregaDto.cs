using System.ComponentModel.DataAnnotations;

namespace Rebloom.Api.Dtos;

/// <summary>Entrada de <c>POST /api/lotes/{id}/entrega</c>: el centro donde se entrega.</summary>
public record RegistrarEntregaDto([Required] Guid? CentroId);
