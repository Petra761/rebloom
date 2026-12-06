using Rebloom.Api.Dtos;
using Rebloom.Api.Models;

namespace Rebloom.Api.Services;

/// <summary>Publicación, consulta y cierre de lotes (contrato, sección "Lotes").</summary>
public interface ILoteService
{
    Task<LoteDetalleDto> CrearAsync(
        Guid usuarioId,
        CrearLoteDto datos,
        CancellationToken cancelacion
    );

    /// <summary>Lotes PUBLISHED, con distancia y filtro por radio si se envía lat y lng.</summary>
    Task<IReadOnlyList<LoteResumenDto>> ListarDisponiblesAsync(
        FiltroLotesDto filtro,
        CancellationToken cancelacion
    );

    /// <summary>Los que publicó el generador, o los que reservó el reciclador.</summary>
    Task<IReadOnlyList<LoteResumenDto>> ListarMiosAsync(
        Guid usuarioId,
        RolUsuario? rol,
        CancellationToken cancelacion
    );

    /// <summary>
    /// Detalle según quién lo pide; 404 si no lo puede ver. Las partes 5 y 6 lo usan para
    /// devolver el lote después de cambiarlo.
    /// </summary>
    Task<LoteDetalleDto> ObtenerAsync(
        Guid id,
        Guid usuarioId,
        RolUsuario? rol,
        CancellationToken cancelacion
    );

    /// <summary>Lotes DELIVERED hacia el centro del usuario; 403 si no es miembro de un centro.</summary>
    Task<IReadOnlyList<LoteResumenDto>> ListarEntregadosAMiCentroAsync(
        Guid usuarioId,
        CancellationToken cancelacion
    );

    /// <summary>El dueño retira el lote: solo desde PUBLISHED.</summary>
    Task<LoteDetalleDto> CerrarAsync(Guid id, Guid usuarioId, CancellationToken cancelacion);
}
