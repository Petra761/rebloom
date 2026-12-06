using Microsoft.EntityFrameworkCore;

namespace Rebloom.Api.Data;

/// <summary>
/// Acceso a PostgreSQL. Las entidades y su configuración llegan en la parte 1 del plan
/// (docs/arquitectura/plan-backend.md). Archivo compartido: solo Arnold crea migraciones.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
