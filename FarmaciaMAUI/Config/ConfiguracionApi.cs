using Microsoft.Maui.Storage;

namespace FarmaciaMAUI.Config;

/// <summary>
/// Dirección base de la API. Se puede sobrescribir en tiempo de ejecución con
/// ConfiguracionApi.EstablecerUrlBase (útil para un dispositivo físico o una IP distinta).
/// </summary>
public static class ConfiguracionApi
{
    private const string UrlBasePredeterminada =
        // Mac Catalyst, iOS Simulator, Windows y dispositivo iOS con el puerto reenviado.
        "http://localhost:5022/api/";

    public static string UrlBase => Preferences.Get(nameof(UrlBase), UrlBasePredeterminada);

    public static void EstablecerUrlBase(string url) =>
        Preferences.Set(nameof(UrlBase), url.TrimEnd('/') + "/");
}
