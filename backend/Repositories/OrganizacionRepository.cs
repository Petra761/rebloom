using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class OrganizacionRepository(AppDbContext db) : IOrganizacionRepository
{
    public Task<Guid?> BuscarNegocioDeAsync(Guid usuarioId, CancellationToken cancelacion) =>
        db
            .MiembrosOrganizacion.AsNoTracking()
            .Where(m =>
                m.UsuarioId == usuarioId && m.Organizacion!.Tipo == TipoOrganizacion.Negocio
            )
            .OrderByDescending(m => m.EsResponsable)
            .Select(m => (Guid?)m.OrganizacionId)
            .FirstOrDefaultAsync(cancelacion);

    public Task<bool> EsMiembroAsync(
        Guid usuarioId,
        Guid organizacionId,
        CancellationToken cancelacion
    ) =>
        db.MiembrosOrganizacion.AnyAsync(
            m => m.UsuarioId == usuarioId && m.OrganizacionId == organizacionId,
            cancelacion
        );

    public Task<bool> EsCentroAsync(Guid organizacionId, CancellationToken cancelacion) =>
        db.Organizaciones.AnyAsync(
            o => o.Id == organizacionId && o.Tipo == TipoOrganizacion.CentroAcopio,
            cancelacion
        );
}
