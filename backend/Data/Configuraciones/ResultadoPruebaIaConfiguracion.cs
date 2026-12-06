using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class ResultadoPruebaIaConfiguracion : IEntityTypeConfiguration<ResultadoPruebaIa>
{
    public void Configure(EntityTypeBuilder<ResultadoPruebaIa> b)
    {
        b.ToTable("resultados_prueba_ia", t =>
        {
            t.HasCheckConstraint("ck_resultados_tiempo", "tiempo_publicacion_ms >= 0");
            t.HasCheckConstraint(
                "ck_resultados_confianza",
                "confianza IS NULL OR confianza BETWEEN 0 AND 1"
            );
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityByDefaultColumn();
        b.Property(x => x.Confianza).HasPrecision(4, 3);
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne<CasoPruebaIa>()
            .WithMany()
            .HasForeignKey(x => x.CasoId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialResultado)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new
            {
                x.CasoId,
                x.Metodo,
                x.Participante,
            })
            .IsUnique();
    }
}
