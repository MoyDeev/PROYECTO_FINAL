using FarmaciaMAUI.ViewModels;

namespace FarmaciaMAUI.Pages.Usuarios;

public partial class AgregarUsuarioPage : ContentPage
{
    private readonly UsuarioViewModel _usuarioViewModel;

    public AgregarUsuarioPage(UsuarioViewModel usuarioViewModel)
    {
        InitializeComponent();
        _usuarioViewModel = usuarioViewModel;
        BindingContext = usuarioViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _usuarioViewModel.CargarRolesCommand.ExecuteAsync(null);
    }

    private async void CancelarBtn_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
