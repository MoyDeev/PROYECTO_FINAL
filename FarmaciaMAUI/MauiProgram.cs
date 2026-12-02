using FarmaciaMAUI.Config;
using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Pages.Cuenta;
using FarmaciaMAUI.Pages.Inventario;
using FarmaciaMAUI.Pages.Productos;
using FarmaciaMAUI.Pages.Roles;
using FarmaciaMAUI.Pages.Sesion;
using FarmaciaMAUI.Pages.Usuarios;
using FarmaciaMAUI.Pages.Venta;
using FarmaciaMAUI.Pages.Ventas;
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

        // Agrega el usuario autenticado a las llamadas para validar permisos en la API.
        builder.Services.AddTransient<SesionHttpHandler>();

        builder.Services.AddHttpClient<ICategoriaServicio, CategoriaServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<IProductoServicio, ProductoServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<ILoteServicio, LoteServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<IRolServicio, RolServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<IUsuarioServicio, UsuarioServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<ISesionServicio, SesionServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<IVentaServicio, VentaServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        builder.Services.AddHttpClient<ICuentaServicio, CuentaServicio>(client =>
        {
            client.BaseAddress = new Uri(ConfiguracionApi.UrlBase);
            client.Timeout = TimeSpan.FromSeconds(30);
        }).AddHttpMessageHandler<SesionHttpHandler>();

        // Datos del usuario autenticado durante la sesión actual
        builder.Services.AddSingleton<SesionActual>();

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

        // Roles
        builder.Services.AddTransient<RolViewModel>();
        builder.Services.AddTransient<ListaRolesPage>();
        builder.Services.AddTransient<AgregarRolPage>();
        builder.Services.AddTransient<EditarRolPage>();
        builder.Services.AddTransient<ConsultarRolPage>();

        // Usuarios
        builder.Services.AddTransient<UsuarioViewModel>();
        builder.Services.AddTransient<ListaUsuariosPage>();
        builder.Services.AddTransient<AgregarUsuarioPage>();
        builder.Services.AddTransient<EditarUsuarioPage>();
        builder.Services.AddTransient<ConsultarUsuarioPage>();

        // Lotes e inventario
        builder.Services.AddTransient<InventarioViewModel>();
        builder.Services.AddTransient<InventarioPage>();

        // Punto de venta
        builder.Services.AddTransient<PuntoDeVentaViewModel>();
        builder.Services.AddTransient<PuntoDeVentaPage>();

        // Historial de ventas
        builder.Services.AddTransient<HistorialVentasViewModel>();
        builder.Services.AddTransient<HistorialVentasPage>();
        builder.Services.AddTransient<ConsultarVentaPage>();

        // Inicio de sesión
        builder.Services.AddTransient<IniciarSesionViewModel>();
        builder.Services.AddTransient<IniciarSesionPage>();

        // Mi cuenta y cambio de contraseña
        builder.Services.AddTransient<MiCuentaViewModel>();
        builder.Services.AddTransient<MiCuentaPage>();
        builder.Services.AddTransient<CambiarContrasenaViewModel>();
        builder.Services.AddTransient<CambiarContrasenaPage>();

        // Menú principal
        builder.Services.AddTransient<AppShell>();

        return builder.Build();
    }
}
