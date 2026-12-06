using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class UbicacionLoteConfiguracion : IEntityTypeConfiguration<UbicacionLote>
{
    public void Configure(EntityTypeBuilder<UbicacionLote> b)
    {
        b.ToTable("ubicaciones_lote", t =>
        {
            t.HasCheckConstraint("ck_ubicaciones_latitud", "latitud BETWEEN -90 AND 90");
            t.HasCheckConstraint("ck_ubicaciones_longitud", "longitud BETWEEN -180 AND 180");
        });
        b.HasKey(x => x.LoteId);
        b.Property(x => x.Latitud).HasPrecision(9, 6);
        b.Property(x => x.Longitud).HasPrecision(9, 6);
    }
}
