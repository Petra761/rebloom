using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class CasoPruebaIaConfiguracion : IEntityTypeConfiguration<CasoPruebaIa>
{
    public void Configure(EntityTypeBuilder<CasoPruebaIa> b)
    {
        b.ToTable("casos_prueba_ia");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).UseIdentityByDefaultColumn();
        b.HasIndex(x => x.StorageKey).IsUnique();
        b.Property(x => x.CreadoEn).HasDefaultValueSql("now()");
        b.HasOne<Material>()
            .WithMany()
            .HasForeignKey(x => x.MaterialReal)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
