using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class EntregaConfiguracion : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> b)
    {
        b.ToTable("entregas", t =>
        {
            t.HasCheckConstraint(
                "ck_entregas_pesos",
                "estado = 'entregada' OR (peso_recibido_kg IS NOT NULL AND peso_aceptado_kg IS NOT NULL "
                    + "AND peso_rechazado_kg IS NOT NULL AND peso_aceptado_kg >= 0 AND peso_rechazado_kg >= 0 "
                    + "AND peso_aceptado_kg + peso_rechazado_kg = peso_recibido_kg)"
            );
            t.HasCheckConstraint(
                "ck_entregas_motivo",
                "COALESCE(peso_rechazado_kg, 0) = 0 OR (motivo_rechazo IS NOT NULL AND btrim(motivo_rechazo) <> '')"
            );
            t.HasCheckConstraint(
                "ck_entregas_estado",
                "(estado <> 'recibida' OR peso_rechazado_kg = 0) AND (estado <> 'rechazada_parcial' OR peso_rechazado_kg > 0)"
            );
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.EntregadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.PesoRecibidoKg).HasPrecision(10, 2);
        b.Property(x => x.PesoAceptadoKg).HasPrecision(10, 2);
        b.Property(x => x.PesoRechazadoKg).HasPrecision(10, 2);
        b.Property(x => x.PrecioPorKgAplicado).HasPrecision(10, 2);
        b.Property(x => x.ValorReferencialBob).HasPrecision(12, 2);

        // Un lote se entrega completo a un solo centro.
        b.HasOne<Lote>()
            .WithOne(l => l.Entrega)
            .HasForeignKey<Entrega>(x => x.LoteId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.LoteId).IsUnique();
        b.HasOne<Recogida>()
            .WithOne()
            .HasForeignKey<Entrega>(x => x.RecogidaId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.RecogidaId).IsUnique();
        b.HasOne(x => x.Centro)
            .WithMany()
            .HasForeignKey(x => x.CentroId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.RecicladorId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.RecibidoPor)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<PrecioCentro>()
            .WithMany()
            .HasForeignKey(x => x.PrecioAplicadoId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CentroId, x.Estado });
    }
}
