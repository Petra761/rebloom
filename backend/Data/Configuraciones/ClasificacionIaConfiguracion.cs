using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class ClasificacionIaConfiguracion : IEntityTypeConfiguration<ClasificacionIa>
{
    public void Configure(EntityTypeBuilder<ClasificacionIa> b)
    {
        b.ToTable("clasificaciones_ia", t =>
        {
            t.HasCheckConstraint(
                "ck_clasificaciones_entrada",
                "foto_id IS NOT NULL OR texto_entrada IS NOT NULL"
            );
            t.HasCheckConstraint(
                "ck_clasificaciones_confianza",
                "confianza IS NULL OR confianza BETWEEN 0 AND 1"
            );
            t.HasCheckConstraint(
                "ck_clasificaciones_corregida",
                "decision IS DISTINCT FROM 'corregida' OR material_confirmado IS DISTINCT FROM material_propuesto"
            );
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.Confianza).HasPrecision(4, 3);
        b.Property(x => x.Observaciones).HasColumnType("text[]");
        b.Property(x => x.RespuestaCruda).HasColumnType("jsonb");
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.SolicitadoPor)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Foto>().WithMany().HasForeignKey(x => x.FotoId).OnDelete(DeleteBehavior.SetNull);
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialPropuesto)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialConfirmado)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.DecididoPor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
