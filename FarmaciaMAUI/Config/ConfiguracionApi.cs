using Microsoft.Maui.Storage;

namespace FarmaciaMAUI.Config;

/// <summary>
/// Dirección base de la API. Se puede sobrescribir en tiempo de ejecución con
/// ConfiguracionApi.EstablecerUrlBase (útil para un dispositivo físico o una IP distinta).
/// </summary>
public static class ConfiguracionApi
{
    private const string UrlBasePredeterminada =
#if ANDROID
        // El emulador de Android ve la máquina host en 10.0.2.2.
        "http://10.0.2.2:5022/api/";
#else
        // Mac Catalyst, iOS Simulator, Windows y iOS dispositivo con el puerto reenviado.
        "http://localhost:5022/api/";
#endif

    public static string UrlBase => Preferences.Get(nameof(UrlBase), UrlBasePredeterminada);

    public static void EstablecerUrlBase(string url) =>
        Preferences.Set(nameof(UrlBase), url.TrimEnd('/') + "/");
}
