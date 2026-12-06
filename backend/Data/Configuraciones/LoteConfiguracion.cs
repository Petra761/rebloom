using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class LoteConfiguracion : IEntityTypeConfiguration<Lote>
{
    public void Configure(EntityTypeBuilder<Lote> b)
    {
        b.ToTable("lotes", t =>
        {
            t.HasCheckConstraint("ck_lotes_cantidad", "cantidad_declarada > 0");
            t.HasCheckConstraint(
                "ck_lotes_peso",
                "peso_declarado_kg IS NULL OR peso_declarado_kg > 0"
            );
            t.HasCheckConstraint("ck_lotes_latitud", "latitud_aprox BETWEEN -90 AND 90");
            t.HasCheckConstraint("ck_lotes_longitud", "longitud_aprox BETWEEN -180 AND 180");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.CantidadDeclarada).HasPrecision(10, 2);
        b.Property(x => x.PesoDeclaradoKg).HasPrecision(10, 2);
        b.Property(x => x.LatitudAprox).HasPrecision(7, 4);
        b.Property(x => x.LongitudAprox).HasPrecision(7, 4);
        b.Property(x => x.PublicadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.ActualizadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.Version).IsConcurrencyToken();

        b.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.CreadoPor)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Foto)
            .WithMany()
            .HasForeignKey(x => x.FotoId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Clasificacion)
            .WithMany()
            .HasForeignKey(x => x.ClasificacionId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialCodigo)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Zona>().WithMany().HasForeignKey(x => x.ZonaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ubicacion)
            .WithOne()
            .HasForeignKey<UbicacionLote>(u => u.LoteId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => new { x.ZonaId, x.MaterialCodigo })
            .HasDatabaseName("idx_lotes_disponibles")
            .HasFilter("estado = 'PUBLISHED'");
        b.HasIndex(x => new { x.OrganizacionId, x.Estado }).HasDatabaseName("idx_lotes_org");
        b.HasIndex(x => x.ActualizadoEn).HasDatabaseName("idx_lotes_sync");
    }
}
