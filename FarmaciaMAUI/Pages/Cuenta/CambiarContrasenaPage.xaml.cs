using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Cuenta;

public partial class CambiarContrasenaPage : ContentPage
{
    private readonly CambiarContrasenaViewModel _viewModel;

    public CambiarContrasenaPage(CambiarContrasenaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Preparar();
    }
}
