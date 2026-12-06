using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Api.Data;

/// <summary>
/// Aplica las migraciones y carga datos de demostración si la base no tiene usuarios.
/// Solo corre con <c>DB_INICIALIZAR=true</c>. Todo queda marcado <c>es_dato_prueba</c>.
/// </summary>
public class SemillaDatos(
    AppDbContext db,
    IPasswordHasher<Usuario> hasher,
    IConfiguration configuracion,
    ILogger<SemillaDatos> logger
)
{
    public const string Dominio = "demo.bo";

    /// <summary>JPEG de 48×48 px usado en las fotos de los lotes de demo.</summary>
    private static readonly byte[] FotoDemo = Convert.FromBase64String(
        "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAMCAgMCAgMDAwMEAwMEBQgFBQQEBQoHBwYIDAoMDAsKCwsNDhIQDQ4RDgsLEBYQERMUFRUVDA8XGBYUGBIUFRT/2wBDAQMEBAUEBQkFBQkUDQsNFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBT/wAARCAAwADADASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwDq6KK5H/hPv+nH/wAjf/Y1+ZpN7H3t7HXUVyP/AAn3/Tj/AORv/saP+E+/6cf/ACN/9jT5WK6Ouorkf+E+/wCnH/yN/wDY111Jprcd7hXklet15JVwJkFFFFaEBXrdeSV63Wcy4hXI/wDCA/8AT9/5B/8Asq66ioTa2Ktc5H/hAf8Ap+/8g/8A2VH/AAgP/T9/5B/+yrrqKfMxWRyP/CA/9P3/AJB/+yrrqKKTbe47WP/Z"
    );

    public static async Task InicializarAsync(IServiceProvider servicios)
    {
        await using var alcance = servicios.CreateAsyncScope();
        var semilla = ActivatorUtilities.CreateInstance<SemillaDatos>(alcance.ServiceProvider);
        await semilla.EjecutarAsync();
    }

    public async Task EjecutarAsync(CancellationToken cancelacion = default)
    {
        await db.Database.MigrateAsync(cancelacion);

        if (await db.Usuarios.AnyAsync(cancelacion))
        {
            logger.LogInformation("La base ya tiene usuarios: no se cargan datos de demostración");
            return;
        }

        var contrasena = configuracion["SEED_CONTRASENA_DEMO"];
        if (string.IsNullOrWhiteSpace(contrasena))
        {
            logger.LogWarning("Falta SEED_CONTRASENA_DEMO: no se cargan datos de demostración");
            return;
        }

        // Todo en Santa Cruz de la Sierra. Coordenadas aproximadas de cada zona.
        // Las cuentas y su uso están en docs/hackaton/cuentas-demo.md.
        var ahora = DateTime.UtcNow;
        var centroCiudad = CrearZona("Centro");
        var equipetrol = CrearZona("Equipetrol");
        var plan3000 = CrearZona("Plan 3000");
        var villa1roMayo = CrearZona("Villa 1ro de Mayo");
        db.Zonas.AddRange(centroCiudad, equipetrol, plan3000, villa1roMayo);

        var admin = CrearUsuario(RolUsuario.Admin, "Administración ReBloom", "admin", contrasena);

        // Negocios (GENERATOR): cada uno con su organización y sus lotes publicados.
        var generador = CrearUsuario(
            RolUsuario.Generator,
            "Tienda Demo Centro",
            "generador",
            contrasena
        );
        var generador2 = CrearUsuario(
            RolUsuario.Generator,
            "Restaurante Demo Equipetrol",
            "generador2",
            contrasena
        );
        var generador3 = CrearUsuario(
            RolUsuario.Generator,
            "Minimarket Demo Plan 3000",
            "generador3",
            contrasena
        );

        // Recicladores (RECYCLER): no tienen organización.
        var reciclador = CrearUsuario(
            RolUsuario.Recycler,
            "Reciclador Demo Centro",
            "reciclador",
            contrasena
        );
        var reciclador2 = CrearUsuario(
            RolUsuario.Recycler,
            "Recicladora Demo Villa 1ro de Mayo",
            "reciclador2",
            contrasena
        );
        var reciclador3 = CrearUsuario(
            RolUsuario.Recycler,
            "Reciclador Demo Plan 3000",
            "reciclador3",
            contrasena
        );

        // Centros de acopio (COLLECTION_CENTER).
        var centroNorteUsuario = CrearUsuario(
            RolUsuario.CollectionCenter,
            "Acopio Norte",
            "centro",
            contrasena
        );
        var centroSurUsuario = CrearUsuario(
            RolUsuario.CollectionCenter,
            "Acopio Sur",
            "centro2",
            contrasena
        );
        var centroPlan3000Usuario = CrearUsuario(
            RolUsuario.CollectionCenter,
            "Acopio Plan 3000",
            "centro3",
            contrasena
        );
        db.Usuarios.AddRange(
            admin,
            generador,
            generador2,
            generador3,
            reciclador,
            reciclador2,
            reciclador3,
            centroNorteUsuario,
            centroSurUsuario,
            centroPlan3000Usuario
        );

        var negocio = CrearOrganizacion(
            TipoOrganizacion.Negocio,
            "Tienda Demo Centro",
            centroCiudad,
            -17.7833m,
            -63.1821m,
            generador
        );
        var negocio2 = CrearOrganizacion(
            TipoOrganizacion.Negocio,
            "Restaurante Demo Equipetrol",
            equipetrol,
            -17.7655m,
            -63.1965m,
            generador2
        );
        var negocio3 = CrearOrganizacion(
            TipoOrganizacion.Negocio,
            "Minimarket Demo Plan 3000",
            plan3000,
            -17.8268m,
            -63.1275m,
            generador3
        );
        var centroNorte = CrearOrganizacion(
            TipoOrganizacion.CentroAcopio,
            "Acopio Norte (demo)",
            equipetrol,
            -17.7600m,
            -63.1900m,
            centroNorteUsuario
        );
        var centroSur = CrearOrganizacion(
            TipoOrganizacion.CentroAcopio,
            "Acopio Sur (demo)",
            centroCiudad,
            -17.8100m,
            -63.1750m,
            centroSurUsuario
        );
        var centroPlan3000 = CrearOrganizacion(
            TipoOrganizacion.CentroAcopio,
            "Acopio Plan 3000 (demo)",
            plan3000,
            -17.8220m,
            -63.1330m,
            centroPlan3000Usuario
        );
        centroNorte.Verificada = true;
        centroNorte.VerificadaPor = admin.Id;
        centroNorte.VerificadaEn = ahora;
        db.Organizaciones.AddRange(
            negocio,
            negocio2,
            negocio3,
            centroNorte,
            centroSur,
            centroPlan3000
        );

        // Precios de demostración (se muestran con esDemo = true), no cotizaciones reales.
        db.PreciosCentro.AddRange(
            CrearPrecio(
                centroNorte,
                "PET",
                1.50m,
                "Botellas limpias, sin tapa",
                5,
                centroNorteUsuario
            ),
            CrearPrecio(
                centroNorte,
                "CARDBOARD",
                0.80m,
                "Cartón seco y doblado",
                10,
                centroNorteUsuario
            ),
            CrearPrecio(centroSur, "PET", 1.30m, "Botellas limpias", 3, centroSurUsuario),
            CrearPrecio(centroSur, "CARDBOARD", 0.90m, "Cartón seco", 5, centroSurUsuario),
            CrearPrecio(
                centroPlan3000,
                "PET",
                1.40m,
                "Botellas aplastadas y sin etiqueta",
                5,
                centroPlan3000Usuario
            ),
            CrearPrecio(
                centroPlan3000,
                "CARDBOARD",
                0.70m,
                "Cartón seco, sin cinta",
                10,
                centroPlan3000Usuario
            )
        );

        AgregarLote(
            negocio,
            generador,
            "CARDBOARD",
            "8 cajas grandes",
            8,
            UnidadCantidad.Box,
            12m,
            -17.7833m,
            -63.1821m
        );
        AgregarLote(
            negocio,
            generador,
            "PET",
            "2 bolsas de botellas",
            2,
            UnidadCantidad.Bag,
            null,
            -17.7861m,
            -63.1795m
        );
        AgregarLote(
            negocio,
            generador,
            "CARDBOARD",
            "1 saco de cartón suelto",
            1,
            UnidadCantidad.Sack,
            6.5m,
            -17.7810m,
            -63.1850m
        );
        AgregarLote(
            negocio2,
            generador2,
            "PET",
            "4 bolsas de botellas de refresco",
            4,
            UnidadCantidad.Bag,
            9m,
            -17.7655m,
            -63.1965m
        );
        AgregarLote(
            negocio2,
            generador2,
            "CARDBOARD",
            "Cajas de verduras desarmadas",
            6,
            UnidadCantidad.Box,
            7.5m,
            -17.7662m,
            -63.1958m
        );
        AgregarLote(
            negocio3,
            generador3,
            "CARDBOARD",
            "2 sacos de cajas de galletas",
            2,
            UnidadCantidad.Sack,
            10m,
            -17.8268m,
            -63.1275m
        );
        AgregarLote(
            negocio3,
            generador3,
            "PET",
            "1 saco de botellas de agua",
            1,
            UnidadCantidad.Sack,
            null,
            -17.8275m,
            -63.1282m
        );

        await db.SaveChangesAsync(cancelacion);
        logger.LogInformation(
            "Datos de demostración cargados: 10 usuarios, 6 organizaciones, 6 precios y 7 lotes"
        );
    }

    private static Zona CrearZona(string nombre) =>
        new()
        {
            Nombre = nombre,
            Municipio = "Santa Cruz de la Sierra",
            Departamento = "Santa Cruz",
            EsPiloto = true,
        };

    private Usuario CrearUsuario(RolUsuario rol, string nombre, string alias, string contrasena)
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Rol = rol,
            NombreVisible = nombre,
            Email = $"{alias}@{Dominio}",
            EsDatoPrueba = true,
        };
        usuario.PasswordHash = hasher.HashPassword(usuario, contrasena);
        return usuario;
    }

    private static Organizacion CrearOrganizacion(
        TipoOrganizacion tipo,
        string nombre,
        Zona zona,
        decimal latitud,
        decimal longitud,
        Usuario responsable
    )
    {
        var organizacion = new Organizacion
        {
            Id = Guid.NewGuid(),
            Tipo = tipo,
            Nombre = nombre,
            Latitud = latitud,
            Longitud = longitud,
            Zona = zona,
            EsDatoPrueba = true,
        };
        organizacion.Miembros.Add(
            new MiembroOrganizacion { UsuarioId = responsable.Id, EsResponsable = true }
        );
        return organizacion;
    }

    private static PrecioCentro CrearPrecio(
        Organizacion centro,
        string material,
        decimal precio,
        string calidad,
        decimal minimoKg,
        Usuario publicadoPor
    ) =>
        new()
        {
            CentroId = centro.Id,
            MaterialCodigo = material,
            PrecioPorKg = precio,
            CalidadRequerida = calidad,
            CantidadMinimaKg = minimoKg,
            Fuente = "Dato de demostración",
            PublicadoPor = publicadoPor.Id,
            EsDatoPrueba = true,
        };

    private void AgregarLote(
        Organizacion negocio,
        Usuario generador,
        string material,
        string descripcion,
        decimal cantidad,
        UnidadCantidad unidad,
        decimal? kg,
        decimal latitud,
        decimal longitud
    )
    {
        var foto = new Foto
        {
            Id = Guid.NewGuid(),
            UsuarioId = generador.Id,
            Contenido = FotoDemo,
            Bytes = FotoDemo.Length,
            CapturadaEn = DateTime.UtcNow,
        };
        var lote = new Lote
        {
            Id = Guid.NewGuid(),
            OrganizacionId = negocio.Id,
            CreadoPor = generador.Id,
            FotoId = foto.Id,
            MaterialCodigo = material,
            Contaminacion = Contaminacion.None,
            Descripcion = descripcion,
            MetodoPublicacion = MetodoPublicacion.SinIa,
            CantidadDeclarada = cantidad,
            UnidadDeclarada = unidad,
            PesoDeclaradoKg = kg,
            LatitudAprox = UbicacionAproximada.Redondear(latitud),
            LongitudAprox = UbicacionAproximada.Redondear(longitud),
            EsDatoPrueba = true,
            Ubicacion = new UbicacionLote { Latitud = latitud, Longitud = longitud },
        };
        db.Fotos.Add(foto);
        db.Lotes.Add(lote);
        db.HistorialEstadosLote.Add(
            new HistorialEstadoLote
            {
                LoteId = lote.Id,
                EstadoNuevo = EstadoLote.Published,
                Origen = OrigenCambio.Sistema,
                Detalle = "Dato de demostración",
            }
        );
    }
}
