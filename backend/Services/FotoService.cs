using Rebloom.Api.Data.Configuraciones;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class FotoService(IFotoRepository fotos, TimeProvider reloj) : IFotoService
{
    /// <summary>Todo JPEG empieza con estos bytes (SOI y el primer marcador).</summary>
    private static readonly byte[] FirmaJpeg = [0xFF, 0xD8, 0xFF];

    public async Task<FotoRecibidaDto> SubirAsync(
        Guid usuarioId,
        SubirFotoDto datos,
        CancellationToken cancelacion
    )
    {
        var archivo = datos.Foto;
        if (archivo is null || archivo.Length == 0)
        {
            throw new ErrorDeNegocio(CodigosError.FotoInvalida, StatusCodes.Status400BadRequest);
        }
        if (archivo.Length > FotoConfiguracion.BytesMaximos)
        {
            throw new ErrorDeNegocio(
                CodigosError.FotoMuyGrande,
                StatusCodes.Status413PayloadTooLarge
            );
        }

        byte[] contenido;
        using (var memoria = new MemoryStream((int)archivo.Length))
        {
            await archivo.CopyToAsync(memoria, cancelacion);
            contenido = memoria.ToArray();
        }
        if (!contenido.AsSpan().StartsWith(FirmaJpeg))
        {
            throw new ErrorDeNegocio(
                CodigosError.FormatoNoSoportado,
                StatusCodes.Status415UnsupportedMediaType
            );
        }

        var id = datos.IdCliente!.Value;
        var existente = await fotos.BuscarAsync(id, cancelacion);
        if (existente is not null)
        {
            return MismaFotoDelUsuario(existente, usuarioId);
        }

        var foto = new Foto
        {
            Id = id,
            UsuarioId = usuarioId,
            Contenido = contenido,
            Bytes = contenido.Length,
            CapturadaEn = EnUtc(datos.CapturadaEn!.Value),
            RecibidaEn = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime),
        };
        if (await fotos.AgregarAsync(foto, cancelacion))
        {
            return new FotoRecibidaDto(foto.Id, foto.RecibidaEn);
        }

        // Otra petición con el mismo id ganó la carrera: se responde según de quién sea.
        var ganadora = await fotos.BuscarAsync(id, cancelacion)
            ?? throw new InvalidOperationException($"La foto {id} chocó pero no existe");
        return MismaFotoDelUsuario(ganadora, usuarioId);
    }

    public async Task<byte[]> ObtenerContenidoAsync(Guid id, CancellationToken cancelacion)
    {
        var foto = await fotos.BuscarAsync(id, cancelacion);
        if (foto is null || foto.Oculta)
        {
            throw new ErrorDeNegocio(CodigosError.NoEncontrado, StatusCodes.Status404NotFound);
        }
        return foto.Contenido;
    }

    /// <summary>El id es la Idempotency-Key: si lo usó otro usuario, la clave ya está en uso.</summary>
    private static FotoRecibidaDto MismaFotoDelUsuario(Foto foto, Guid usuarioId) =>
        foto.UsuarioId == usuarioId
            ? new FotoRecibidaDto(foto.Id, foto.RecibidaEn)
            : throw new ErrorDeNegocio(CodigosError.ClaveEnUso, StatusCodes.Status409Conflict);

    /// <summary>
    /// PostgreSQL guarda microsegundos y .NET, 100 ns: se trunca para que la respuesta
    /// de ahora sea igual a la que se lee después.
    /// </summary>
    private static DateTime EnMicrosegundos(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % 10, fecha.Kind);

    private static DateTime EnUtc(DateTime fecha) =>
        fecha.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
            : fecha.ToUniversalTime();
}
