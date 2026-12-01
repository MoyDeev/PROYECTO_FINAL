using FarmaciaMAUI.Config;
using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Pages.Productos;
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

        builder.Services.AddHttpClient<IProductoServicio, ProductoServicio>(client =>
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

        // Productos
        builder.Services.AddTransient<ProductoViewModel>();
        builder.Services.AddTransient<ListaProductosPage>();
        builder.Services.AddTransient<AgregarProductoPage>();
        builder.Services.AddTransient<EditarProductoPage>();
        builder.Services.AddTransient<ConsultarProductoPage>();

        return builder.Build();
    }
}
