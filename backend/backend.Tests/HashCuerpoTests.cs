using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Rebloom.Api.Infraestructura;

namespace Rebloom.Tests;

public class HashCuerpoTests
{
    [Fact]
    public void DeBytes_EsIgualParaElMismoCuerpoYDistintoParaOtro()
    {
        var a = HashCuerpo.DeBytes("{\"x\":1}"u8);
        var b = HashCuerpo.DeBytes("{\"x\":1}"u8);
        var c = HashCuerpo.DeBytes("{\"x\":2}"u8);

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
        Assert.Equal(64, a.Length);
    }

    [Fact]
    public async Task DeFormulario_NoDependeDelOrdenDeLosCampos()
    {
        var primero = new FormCollection(
            new Dictionary<string, StringValues> { ["a"] = "1", ["b"] = "2" }
        );
        var segundo = new FormCollection(
            new Dictionary<string, StringValues> { ["b"] = "2", ["a"] = "1" }
        );
        var distinto = new FormCollection(
            new Dictionary<string, StringValues> { ["a"] = "1", ["b"] = "3" }
        );

        Assert.Equal(
            await HashCuerpo.DeFormularioAsync(primero),
            await HashCuerpo.DeFormularioAsync(segundo)
        );
        Assert.NotEqual(
            await HashCuerpo.DeFormularioAsync(primero),
            await HashCuerpo.DeFormularioAsync(distinto)
        );
    }
}
