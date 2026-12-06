using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class FotoConfiguracion : IEntityTypeConfiguration<Foto>
{
    public const int BytesMaximos = 2 * 1024 * 1024;

    public void Configure(EntityTypeBuilder<Foto> b)
    {
        b.ToTable("fotos", t =>
            t.HasCheckConstraint("ck_fotos_bytes", $"bytes > 0 AND bytes <= {BytesMaximos}")
        );
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Contenido).HasColumnType("bytea");
        b.Property(x => x.MimeType).HasDefaultValue("image/jpeg");
        b.Property(x => x.RecibidaEn).HasDefaultValueSql("now()");
        b.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
