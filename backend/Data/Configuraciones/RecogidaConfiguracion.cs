using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class RecogidaConfiguracion : IEntityTypeConfiguration<Recogida>
{
    public void Configure(EntityTypeBuilder<Recogida> b)
    {
        b.ToTable("recogidas", t =>
        {
            t.HasCheckConstraint(
                "ck_recogidas_medido",
                "NOT peso_fue_medido OR peso_recogido_kg IS NOT NULL"
            );
            t.HasCheckConstraint(
                "ck_recogidas_peso",
                "peso_recogido_kg IS NULL OR peso_recogido_kg >= 0"
            );
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.PesoRecogidoKg).HasPrecision(10, 2);
        b.Property(x => x.RecogidoEn).HasDefaultValueSql("now()");
        b.Property(x => x.SincronizadoEn).HasDefaultValueSql("now()");
        b.HasOne(x => x.Reserva)
            .WithOne(r => r.Recogida)
            .HasForeignKey<Recogida>(x => x.ReservaId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.ReservaId).IsUnique();
        b.HasOne<Lote>().WithMany().HasForeignKey(x => x.LoteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.RecicladorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
