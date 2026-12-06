namespace Rebloom.Tests.BaseDatos;

/// <summary>Pruebas que necesitan PostgreSQL (requieren Docker en marcha).</summary>
[CollectionDefinition(Nombre)]
public class ColeccionBaseDatos : ICollectionFixture<ContenedorPostgres>
{
    public const string Nombre = "BaseDatos";
}
