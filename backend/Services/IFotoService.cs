using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Fotos JPEG que se suben antes del lote.</summary>
public interface IFotoService
{
    /// <summary>Guarda la foto con el id del cliente. Si ya es del mismo usuario, devuelve lo guardado.</summary>
    Task<FotoRecibidaDto> SubirAsync(
        Guid usuarioId,
        SubirFotoDto datos,
        CancellationToken cancelacion
    );

    /// <summary>Bytes JPEG de la foto. Lanza <c>404 no_encontrado</c> si no existe o está oculta.</summary>
    Task<byte[]> ObtenerContenidoAsync(Guid id, CancellationToken cancelacion);
}
