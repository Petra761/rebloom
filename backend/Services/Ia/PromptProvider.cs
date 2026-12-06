
namespace Rebloom.Api.Services.Ia;

public class PromptProvider
{
    private readonly IWebHostEnvironment _environment;

    public PromptProvider(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> ObtenerPlantillaAsync(
        string idioma,
        CancellationToken cancellationToken = default)
    {
        var idiomaNormalizado = idioma?.Trim().ToLowerInvariant();

        var carpetaIdioma = idiomaNormalizado switch
        {
            "es" => "es",
            "en" => "en",
            _ => throw new ArgumentException(
                "El idioma debe ser 'es' o 'en'.",
                nameof(idioma))
        };

        var rutaPlantilla = Path.Combine(
            _environment.ContentRootPath,
            "Plantillas",
            carpetaIdioma,
            "clasificacion-residuos.md");

        if (!File.Exists(rutaPlantilla))
        {
            throw new FileNotFoundException(
                $"No se encontró la plantilla de clasificación para el idioma '{carpetaIdioma}'.",
                rutaPlantilla);
        }

        return await File.ReadAllTextAsync(
            rutaPlantilla,
            cancellationToken);
    }
}
