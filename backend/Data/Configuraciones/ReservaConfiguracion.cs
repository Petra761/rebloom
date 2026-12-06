using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class ReservaConfiguracion : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> b)
    {
        b.ToTable("reservas", t =>
            t.HasCheckConstraint("ck_reservas_expira", "expira_en > confirmada_en")
        );
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.ConfirmadaEn).HasDefaultValueSql("now()");
        b.HasOne(x => x.Lote)
            .WithMany(l => l.Reservas)
            .HasForeignKey(x => x.LoteId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.RecicladorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Máximo una reserva activa por lote, aunque dos recicladores reserven a la vez.
        b.HasIndex(x => x.LoteId)
            .IsUnique()
            .HasDatabaseName("uq_reserva_activa_por_lote")
            .HasFilter("estado = 'CONFIRMED'");
        b.HasIndex(x => new { x.RecicladorId, x.Estado });
    }
}
