using FarmaciaMAUI.Config;
using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Services;
using FarmaciaMAUI.ViewModels;
using Microsoft.Extensions.Logging;

namespace FarmaciaMAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddHttpClient<ICategoriaServicio, CategoriaServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Categorías
        builder.Services.AddTransient<CategoriaViewModel>();
        builder.Services.AddTransient<ListaCategoriasPage>();
        builder.Services.AddTransient<AgregarCategoriaPage>();
        builder.Services.AddTransient<EditarCategoriaPage>();
        builder.Services.AddTransient<ConsultarCategoria>();

        return builder.Build();
    }
}
