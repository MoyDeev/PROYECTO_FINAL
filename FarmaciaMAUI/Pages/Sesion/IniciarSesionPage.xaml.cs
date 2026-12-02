using FarmaciaMAUI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FarmaciaMAUI.Pages.Sesion;

public partial class IniciarSesionPage : ContentPage
{
    private readonly IniciarSesionViewModel _viewModel;
    private readonly IServiceProvider _servicios;

    public IniciarSesionPage(IniciarSesionViewModel viewModel, IServiceProvider servicios)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _servicios = servicios;
        BindingContext = viewModel;
        _viewModel.SesionIniciada += AlIniciarSesion;
    }

    // Al validar las credenciales se reemplaza la ventana por el menú principal.
    private void AlIniciarSesion(object? sender, EventArgs e)
    {
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = _servicios.GetRequiredService<AppShell>();
        }
    }
}
