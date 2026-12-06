using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class PrecioService(
    IPrecioRepository precios,
    IMaterialRepository materiales,
    IOrganizacionRepository organizaciones,
    TimeProvider reloj
) : IPrecioService
{
    /// <summary>Si otra petición del mismo centro y material gana a la vez, se reintenta.</summary>
    private const int Intentos = 3;

    /// <summary>Límite de numeric(10,2).</summary>
    private const decimal ValorMaximo = 100_000_000m;

    public async Task<IReadOnlyList<PrecioDto>> ListarAsync(
        string? material,
        CancellationToken cancelacion
    )
    {
        var codigo = string.IsNullOrWhiteSpace(material) ? null : material.Trim();
        if (codigo is not null && !await materiales.ExisteAsync(codigo, cancelacion))
        {
            throw DatosInvalidos("material");
        }
        var lista = await precios.ListarVigentesAsync(codigo, LoteService.MaximoLista, cancelacion);
        return lista.Select(p => ADto(p, p.Centro?.Nombre ?? string.Empty)).ToList();
    }

    public async Task<PrecioDto> ActualizarAsync(
        Guid usuarioId,
        string material,
        ActualizarPrecioDto datos,
        CancellationToken cancelacion
    )
    {
        var campos = new List<string>();
        if (!await materiales.EsComerciableAsync(material, cancelacion))
        {
            campos.Add("material");
        }
        if (!EsValorValido(datos.PrecioPorKg!.Value))
        {
            campos.Add("precioPorKg");
        }
        if (!EsValorValido(datos.CantidadMinimaKg!.Value))
        {
            campos.Add("cantidadMinimaKg");
        }
        if (string.IsNullOrWhiteSpace(datos.CalidadRequerida))
        {
            campos.Add("calidadRequerida");
        }
        if (string.IsNullOrWhiteSpace(datos.Fuente))
        {
            campos.Add("fuente");
        }
        if (campos.Count > 0)
        {
            throw DatosInvalidos([.. campos]);
        }

        var centro = await organizaciones.BuscarCentroDeAsync(usuarioId, cancelacion)
            ?? throw new ErrorDeNegocio(CodigosError.SinPermiso, StatusCodes.Status403Forbidden);

        for (var intento = 1; intento <= Intentos; intento++)
        {
            var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
            var nuevo = new PrecioCentro
            {
                CentroId = centro.Id,
                MaterialCodigo = material,
                PrecioPorKg = datos.PrecioPorKg.Value,
                CalidadRequerida = datos.CalidadRequerida.Trim(),
                CantidadMinimaKg = datos.CantidadMinimaKg.Value,
                Fuente = datos.Fuente.Trim(),
                VigenteDesde = ahora,
                PublicadoPor = usuarioId,
                // Un centro de demostración publica precios de demostración.
                EsDatoPrueba = centro.EsDatoPrueba,
                CreadoEn = ahora,
            };
            if (await precios.ReemplazarVigenteAsync(nuevo, ahora, cancelacion))
            {
                return ADto(nuevo, centro.Nombre);
            }
        }
        // Se trata como fallo del servidor: el frontend reintenta con la misma Idempotency-Key.
        throw new InvalidOperationException(
            $"No se pudo reemplazar el precio de {material} del centro {centro.Id}"
        );
    }

    private static PrecioDto ADto(PrecioCentro p, string centroNombre) =>
        new(
            p.CentroId,
            centroNombre,
            p.MaterialCodigo,
            p.PrecioPorKg,
            p.CalidadRequerida,
            p.CantidadMinimaKg,
            p.Fuente,
            p.CreadoEn,
            p.EsDatoPrueba
        );

    /// <summary>Dentro de numeric(10,2): no negativo, bajo el máximo y con 2 decimales como mucho.</summary>
    private static bool EsValorValido(decimal valor) =>
        valor >= 0 && valor < ValorMaximo && decimal.Round(valor, 2) == valor;

    private static ErrorDeNegocio DatosInvalidos(params string[] campos) =>
        new(CodigosError.DatosInvalidos, StatusCodes.Status400BadRequest, new { campos });

    /// <summary>PostgreSQL guarda microsegundos: así la respuesta de ahora es igual a la que se lee después.</summary>
    private static DateTime EnMicrosegundos(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % 10, fecha.Kind);
}
