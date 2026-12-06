using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Rebloom.Tests;

public class SaludTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private readonly HttpClient cliente = fabrica.CreateClient();

    [Fact]
    public async Task Salud_RespondeOkSinToken()
    {
        var respuesta = await cliente.GetAsync("/api/salud");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ok", cuerpo.GetProperty("estado").GetString());
    }

    [Fact]
    public async Task RutaSinToken_Responde401ConCodigo()
    {
        // La política por defecto pide token en toda ruta que no sea [AllowAnonymous].
        var respuesta = await cliente.GetAsync("/api/auth/yo");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("no_autenticado", cuerpo.GetProperty("codigo").GetString());
    }
}
