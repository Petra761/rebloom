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

    public Task<List<Organizacion>> ListarCentrosAsync(int maximo, CancellationToken cancelacion) =>
        db
            .Organizaciones.AsNoTracking()
            .Include(o => o.Zona)
            .Where(o => o.Tipo == TipoOrganizacion.CentroAcopio)
            .OrderByDescending(o => o.CreadoEn)
            .ThenBy(o => o.Nombre)
            .Take(maximo)
            .ToListAsync(cancelacion);

    public Task<Organizacion?> BuscarCentroDeAsync(Guid usuarioId, CancellationToken cancelacion) =>
        db
            .MiembrosOrganizacion.AsNoTracking()
            .Where(m =>
                m.UsuarioId == usuarioId && m.Organizacion!.Tipo == TipoOrganizacion.CentroAcopio
            )
            .OrderByDescending(m => m.EsResponsable)
            .Select(m => m.Organizacion)
            .FirstOrDefaultAsync(cancelacion);
}
