using Microsoft.Maui.Storage;

namespace FarmaciaMAUI.Config;

public static class ApiConfig
{
    private const string DefaultBaseUrl =
#if ANDROID
        "http://10.0.2.2:5022/api/";
#else
        "http://localhost:5022/api/";
#endif

    public static string BaseUrl => Preferences.Get(nameof(BaseUrl), DefaultBaseUrl);

    public static void SetBaseUrl(string url) =>
        Preferences.Set(nameof(BaseUrl), url.TrimEnd('/') + "/");
}
