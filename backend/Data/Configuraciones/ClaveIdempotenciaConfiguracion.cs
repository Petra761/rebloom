using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class ClaveIdempotenciaConfiguracion : IEntityTypeConfiguration<ClaveIdempotencia>
{
    public void Configure(EntityTypeBuilder<ClaveIdempotencia> b)
    {
        b.ToTable("claves_idempotencia");
        b.HasKey(x => new { x.Clave, x.UsuarioId });
        b.Property(x => x.Respuesta).HasColumnType("jsonb");
        b.Property(x => x.CreadaEn).HasDefaultValueSql("now()");
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.CreadaEn).HasDatabaseName("idx_claves_vencimiento");
    }
}
