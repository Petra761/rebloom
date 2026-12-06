using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class OrganizacionConfiguracion : IEntityTypeConfiguration<Organizacion>
{
    public void Configure(EntityTypeBuilder<Organizacion> b)
    {
        b.ToTable("organizaciones", t =>
        {
            t.HasCheckConstraint(
                "ck_organizaciones_latitud",
                "latitud IS NULL OR latitud BETWEEN -90 AND 90"
            );
            t.HasCheckConstraint(
                "ck_organizaciones_longitud",
                "longitud IS NULL OR longitud BETWEEN -180 AND 180"
            );
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.Latitud).HasPrecision(9, 6);
        b.Property(x => x.Longitud).HasPrecision(9, 6);
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.ActualizadoEn).HasDefaultValueSql("now()");
        b.HasOne(x => x.Zona)
            .WithMany()
            .HasForeignKey(x => x.ZonaId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.VerificadaPor)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.Tipo);
    }
}
