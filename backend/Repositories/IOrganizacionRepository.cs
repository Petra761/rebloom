using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>organizaciones</c> y <c>miembros_organizacion</c>.</summary>
public interface IOrganizacionRepository
{
    /// <summary>Id del negocio del que el usuario es miembro, o null si no tiene.</summary>
    Task<Guid?> BuscarNegocioDeAsync(Guid usuarioId, CancellationToken cancelacion);

    /// <summary>True si el usuario es miembro de la organización.</summary>
    Task<bool> EsMiembroAsync(Guid usuarioId, Guid organizacionId, CancellationToken cancelacion);

    /// <summary>True si existe una organización de tipo centro de acopio con ese id.</summary>
    Task<bool> EsCentroAsync(Guid organizacionId, CancellationToken cancelacion);

    /// <summary>Centros de acopio con su zona, de más reciente a más antiguo. Sin seguimiento.</summary>
    Task<List<Organizacion>> ListarCentrosAsync(int maximo, CancellationToken cancelacion);

    /// <summary>El centro de acopio del que el usuario es miembro, o null si no tiene.</summary>
    Task<Organizacion?> BuscarCentroDeAsync(Guid usuarioId, CancellationToken cancelacion);
}
