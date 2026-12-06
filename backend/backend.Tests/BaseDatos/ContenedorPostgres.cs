using Npgsql;
using Testcontainers.PostgreSql;

namespace Rebloom.Tests.BaseDatos;

/// <summary>
/// Un PostgreSQL 16 real en Docker, compartido por las pruebas de la colección
/// <see cref="ColeccionBaseDatos"/>. Cada clase de pruebas usa su propia base.
/// </summary>
public class ContenedorPostgres : IAsyncLifetime
{
    private readonly PostgreSqlContainer contenedor = new PostgreSqlBuilder("postgres:16").Build();

    public string CadenaPara(string baseDeDatos) =>
        new NpgsqlConnectionStringBuilder(contenedor.GetConnectionString())
        {
            Database = baseDeDatos,
        }.ConnectionString;

    public Task InitializeAsync() => contenedor.StartAsync();

    public Task DisposeAsync() => contenedor.DisposeAsync().AsTask();
}
