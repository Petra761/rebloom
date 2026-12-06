using System.Security.Cryptography;
using System.Text;

namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Hash SHA-256 del cuerpo de una petición, para saber si un reintento con la misma
/// Idempotency-Key trae el mismo contenido.
/// </summary>
public static class HashCuerpo
{
    public static string DeBytes(ReadOnlySpan<byte> cuerpo) =>
        Convert.ToHexStringLower(SHA256.HashData(cuerpo));

    /// <summary>
    /// En multipart el separador (boundary) cambia en cada envío, así que se hashean
    /// los campos y los archivos, ordenados por nombre, y no los bytes crudos.
    /// </summary>
    public static async Task<string> DeFormularioAsync(
        IFormCollection formulario,
        CancellationToken cancelacion = default
    )
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var campo in formulario.OrderBy(c => c.Key, StringComparer.Ordinal))
        {
            hash.AppendData(Encoding.UTF8.GetBytes($"campo:{campo.Key}={campo.Value}\n"));
        }
        foreach (var archivo in formulario.Files.OrderBy(a => a.Name, StringComparer.Ordinal))
        {
            hash.AppendData(Encoding.UTF8.GetBytes($"archivo:{archivo.Name}:{archivo.Length}\n"));
            await using var contenido = archivo.OpenReadStream();
            var buffer = new byte[81920];
            int leidos;
            while ((leidos = await contenido.ReadAsync(buffer, cancelacion)) > 0)
            {
                hash.AppendData(buffer, 0, leidos);
            }
        }
        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }
}
