using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class MiembroOrganizacionConfiguracion : IEntityTypeConfiguration<MiembroOrganizacion>
{
    public void Configure(EntityTypeBuilder<MiembroOrganizacion> b)
    {
        b.ToTable("miembros_organizacion");
        b.HasKey(x => new { x.OrganizacionId, x.UsuarioId });
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne(x => x.Organizacion)
            .WithMany(o => o.Miembros)
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Usuario)
            .WithMany(u => u.Membresias)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
