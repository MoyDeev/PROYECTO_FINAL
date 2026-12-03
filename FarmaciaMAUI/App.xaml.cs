using FarmaciaMAUI.Pages.Sesion;
using Microsoft.Extensions.DependencyInjection;

namespace FarmaciaMAUI;

public partial class App : Application
{
    private readonly IServiceProvider _servicios;

    public App(IServiceProvider servicios)
    {
        InitializeComponent();
        _servicios = servicios;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var inicioSesion = _servicios.GetRequiredService<IniciarSesionPage>();
        return new Window(inicioSesion);
    }
}
