using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Cuenta;

public partial class MiCuentaPage : ContentPage
{
    private readonly MiCuentaViewModel _viewModel;

    public MiCuentaPage(MiCuentaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCommand.ExecuteAsync(null);
    }

    private async void CambiarContrasenaBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CambiarContrasenaPage));
    }
}
