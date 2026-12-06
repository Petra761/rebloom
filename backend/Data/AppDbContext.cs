using System.Text;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data;

/// <summary>
/// Acceso a PostgreSQL (esquema <c>rebloom</c>). Cada entidad se configura en
/// <c>Data/Configuraciones/</c>. Archivo compartido: solo Arnold crea migraciones.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const string Esquema = "rebloom";

    public DbSet<Zona> Zonas => Set<Zona>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Organizacion> Organizaciones => Set<Organizacion>();
    public DbSet<MiembroOrganizacion> MiembrosOrganizacion => Set<MiembroOrganizacion>();
    public DbSet<Material> Materiales => Set<Material>();
    public DbSet<Foto> Fotos => Set<Foto>();
    public DbSet<ClasificacionIa> ClasificacionesIa => Set<ClasificacionIa>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<UbicacionLote> UbicacionesLote => Set<UbicacionLote>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Recogida> Recogidas => Set<Recogida>();
    public DbSet<Entrega> Entregas => Set<Entrega>();
    public DbSet<PrecioCentro> PreciosCentro => Set<PrecioCentro>();
    public DbSet<Incidencia> Incidencias => Set<Incidencia>();
    public DbSet<HistorialEstadoLote> HistorialEstadosLote => Set<HistorialEstadoLote>();
    public DbSet<ClaveIdempotencia> ClavesIdempotencia => Set<ClaveIdempotencia>();
    public DbSet<CasoPruebaIa> CasosPruebaIa => Set<CasoPruebaIa>();
    public DbSet<ResultadoPruebaIa> ResultadosPruebaIa => Set<ResultadoPruebaIa>();

    /// <summary>
    /// Opciones de Npgsql: enums nativos con los códigos del contrato e historial de
    /// migraciones dentro del esquema. Se usa en Program.cs y en las pruebas.
    /// </summary>
    public static void ConfigurarNpgsql(NpgsqlDbContextOptionsBuilder npgsql)
    {
        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", Esquema);
        npgsql.MapEnum<RolUsuario>("rol_usuario", Esquema);
        npgsql.MapEnum<EstadoUsuario>("estado_usuario", Esquema);
        npgsql.MapEnum<Idioma>("idioma", Esquema);
        npgsql.MapEnum<TipoOrganizacion>("tipo_organizacion", Esquema);
        npgsql.MapEnum<Contaminacion>("contaminacion", Esquema);
        npgsql.MapEnum<EstadoLote>("estado_lote", Esquema);
        npgsql.MapEnum<UnidadCantidad>("unidad_cantidad", Esquema);
        npgsql.MapEnum<EstadoReserva>("estado_reserva", Esquema);
        npgsql.MapEnum<TipoEntradaIa>("tipo_entrada_ia", Esquema);
        npgsql.MapEnum<ResultadoIa>("resultado_ia", Esquema);
        npgsql.MapEnum<DecisionHumana>("decision_humana", Esquema);
        npgsql.MapEnum<EstadoEntrega>("estado_entrega", Esquema);
        npgsql.MapEnum<TipoIncidencia>("tipo_incidencia", Esquema);
        npgsql.MapEnum<EstadoIncidencia>("estado_incidencia", Esquema);
        npgsql.MapEnum<OrigenCambio>("origen_cambio", Esquema);
        npgsql.MapEnum<MetodoPublicacion>("metodo_publicacion", Esquema);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema(Esquema);
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        AplicarNombresSnakeCase(modelBuilder);
    }

    /// <summary>
    /// Columnas, claves e índices en snake_case (<c>PesoAceptadoKg</c> → <c>peso_aceptado_kg</c>),
    /// salvo los que una configuración ya nombró a mano.
    /// </summary>
    private static void AplicarNombresSnakeCase(ModelBuilder modelBuilder)
    {
        foreach (var entidad in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propiedad in entidad.GetProperties())
            {
                if (propiedad.GetColumnName() == propiedad.Name)
                {
                    propiedad.SetColumnName(ASnakeCase(propiedad.Name));
                }
            }
            foreach (var clave in entidad.GetKeys())
            {
                clave.SetName(clave.GetName()?.ToLowerInvariant());
            }
            foreach (var foranea in entidad.GetForeignKeys())
            {
                foranea.SetConstraintName(foranea.GetConstraintName()?.ToLowerInvariant());
            }
            foreach (var indice in entidad.GetIndexes())
            {
                indice.SetDatabaseName(indice.GetDatabaseName()?.ToLowerInvariant());
            }
        }
    }

    public static string ASnakeCase(string nombre)
    {
        var texto = new StringBuilder(nombre.Length + 8);
        for (var i = 0; i < nombre.Length; i++)
        {
            var c = nombre[i];
            if (
                char.IsUpper(c)
                && i > 0
                && (char.IsLower(nombre[i - 1]) || char.IsDigit(nombre[i - 1]))
            )
            {
                texto.Append('_');
            }
            texto.Append(char.ToLowerInvariant(c));
        }
        return texto.ToString();
    }
}
