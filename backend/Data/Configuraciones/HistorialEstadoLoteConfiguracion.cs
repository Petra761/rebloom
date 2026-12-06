using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class HistorialEstadoLoteConfiguracion : IEntityTypeConfiguration<HistorialEstadoLote>
{
    public void Configure(EntityTypeBuilder<HistorialEstadoLote> b)
    {
        b.ToTable("historial_estados_lote");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityByDefaultColumn();
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne<Lote>().WithMany().HasForeignKey(x => x.LoteId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.CambiadoPor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
