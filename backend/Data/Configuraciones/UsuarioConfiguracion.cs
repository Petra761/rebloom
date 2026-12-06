using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("usuarios");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        b.Property(x => x.Email).HasColumnType("citext");
        b.HasIndex(x => x.Email).IsUnique();
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.Property(x => x.ActualizadoEn).HasDefaultValueSql("now()");
        b.HasOne<Zona>().WithMany().HasForeignKey(x => x.ZonaId).OnDelete(DeleteBehavior.Restrict);
    }
}
