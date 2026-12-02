using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Sesion;

public partial class IniciarSesionPage : ContentPage
{
    private readonly IniciarSesionViewModel _viewModel;

    public IniciarSesionPage(IniciarSesionViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.SesionIniciada += AlIniciarSesion;
    }

    // Al validar las credenciales se reemplaza la ventana por el menú principal.
    private void AlIniciarSesion(object? sender, EventArgs e)
    {
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page = new AppShell();
        }
    }
}
