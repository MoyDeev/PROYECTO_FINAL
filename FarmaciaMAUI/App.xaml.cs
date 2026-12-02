using FarmaciaMAUI.Pages.Sesion;

namespace FarmaciaMAUI;

public partial class App : Application
{
    private readonly IniciarSesionPage _iniciarSesionPage;

    public App(IniciarSesionPage iniciarSesionPage)
    {
        InitializeComponent();
        _iniciarSesionPage = iniciarSesionPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_iniciarSesionPage);
    }
}
