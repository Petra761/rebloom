namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>organizaciones</c> y <c>miembros_organizacion</c>.</summary>
public interface IOrganizacionRepository
{
    /// <summary>Id del negocio del que el usuario es miembro, o null si no tiene.</summary>
    Task<Guid?> BuscarNegocioDeAsync(Guid usuarioId, CancellationToken cancelacion);

    /// <summary>True si el usuario es miembro de la organización.</summary>
    Task<bool> EsMiembroAsync(Guid usuarioId, Guid organizacionId, CancellationToken cancelacion);
}
