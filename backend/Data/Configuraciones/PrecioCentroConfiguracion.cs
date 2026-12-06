using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class PrecioCentroConfiguracion : IEntityTypeConfiguration<PrecioCentro>
{
    public void Configure(EntityTypeBuilder<PrecioCentro> b)
    {
        b.ToTable("precios_centro", t =>
        {
            t.HasCheckConstraint("ck_precios_precio", "precio_por_kg >= 0");
            t.HasCheckConstraint("ck_precios_minimo", "cantidad_minima_kg >= 0");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityByDefaultColumn();
        b.Property(x => x.PrecioPorKg).HasPrecision(10, 2);
        b.Property(x => x.CantidadMinimaKg).HasPrecision(10, 2);
        b.Property(x => x.Moneda).HasColumnType("char(3)").HasDefaultValue("BOB");
        b.Property(x => x.VigenteDesde).HasDefaultValueSql("now()");
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne(x => x.Centro)
            .WithMany()
            .HasForeignKey(x => x.CentroId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialCodigo)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.PublicadoPor)
            .OnDelete(DeleteBehavior.Restrict);

        // Un solo precio vigente por centro y material; el PUT cierra el anterior.
        b.HasIndex(x => new { x.CentroId, x.MaterialCodigo })
            .IsUnique()
            .HasDatabaseName("uq_precio_vigente")
            .HasFilter("vigente_hasta IS NULL");
    }
}
