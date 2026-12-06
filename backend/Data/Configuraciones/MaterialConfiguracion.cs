using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rebloom.Api.Models;

namespace Rebloom.Api.Data.Configuraciones;

public class MaterialConfiguracion : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> b)
    {
        b.ToTable("materiales");
        b.HasKey(x => x.Codigo);

        // Catálogo cerrado del contrato: viaja dentro de la migración.
        b.HasData(
            new Material
            {
                Codigo = "PET",
                EsComerciable = true,
                Orden = 1,
            },
            new Material
            {
                Codigo = "CARDBOARD",
                EsComerciable = true,
                Orden = 2,
            },
            new Material
            {
                Codigo = "MIXED",
                EsComerciable = false,
                Orden = 3,
            },
            new Material
            {
                Codigo = "CONTAMINATED",
                EsComerciable = false,
                Orden = 4,
            },
            new Material
            {
                Codigo = "UNKNOWN",
                EsComerciable = false,
                Orden = 5,
            }
        );
    }
}
